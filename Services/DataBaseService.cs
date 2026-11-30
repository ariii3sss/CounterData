using CounterData.Models;
using CounterData.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CounterData.Services;

public class DataBaseService : IDataBaseService
{
    private dynamic? _1CConnection;
    private dynamic? _connector;

    public (bool isSuccess, string errConnect) Connect(string dbPath)
    {
        Type? comType = Type.GetTypeFromProgID("V83.COMConnector");
        if (comType == null)
        {

            comType = Type.GetTypeFromProgID("V85.COMConnector");
            if (comType == null)
                return (false, "COM Connector не зарегистрирован");
        }

        string connectionString = "File=\"" + dbPath + "\";";

        _connector = Activator.CreateInstance(comType);
        try
        {
            _1CConnection = _connector.Connect(connectionString);
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public void Disconnect()
    {
        if (_1CConnection != null)
            Marshal.FinalReleaseComObject(_1CConnection);

        if (_connector != null)
            Marshal.FinalReleaseComObject(_connector);

        _1CConnection = null;
        _connector = null;
    }

    public (bool isSuccess, List<string> errValidate) ValidateConfig()
    {
        List<string> errValidate = new List<string>();

        //Допустимые названия
        string[] counterCatNames = {"Счетчики","Счетчик","Счётчики","Счётчик", "ПриборУчета",
                                    "ПриборыУчета","ПриборУчёта","ПриборыУчёта"};

        string[] counterAtrNames = { "Счетчик", "Счётчик", "ПриборУчета", "ПриборУчёта" };

        string[] resourceNames = { "Ресурс", "Ресурсы" };

        string[] objCatNames = {"ОбъектУчета", "ОбъектУчёта", "Помещение",
                                "ОбъектыУчета", "ОбъектыУчёта", "Помещения"};

        string[] objAtrNames = { "ОбъектУчета", "ОбъектУчёта", "Помещение" };

        string[] numbersNames = { "КоличествоЦифрНаТабло", "ЦифрНаТабло", "Цифры",
                                "Цифр", "РазрядностьТабло" };

        string[] urlNames = { "URLКамеры", "ПутьККамере", "Камера", "URL" };

        string[] probabilityNames = { "ВероятностьРаспознавания", "Вероятность" };

        string[] valueNames = { "Значение", "Показание" };

        dynamic? metadata = null;
        dynamic? counters = null;
        dynamic? resource = null;
        dynamic? _object = null;
        dynamic? doc = null;

        try
        {
            //Проверка БД
            if (_1CConnection == null)
            {
                errValidate.Add("Подключение не было выполнено");
                return (false, errValidate);
            }

            metadata = _1CConnection.Метаданные;

            if (metadata == null)
            {
                errValidate.Add("Ошибка получения метаданных информационной базы");
                return (false, errValidate);
            }

            counters = FindCatalog(metadata, counterCatNames);
            if (counters == null)
            {
                errValidate.Add("В информационной базе отсутствует справочник \"Счетчики\".\n" +
                    "Допустимые названия справочника: " + String.Join(", ", counterCatNames));
            }
            else
            {
                //Атрибуты счетчика
                ValidateAttribute(counters, new[] { "СерийныйНомер" },
                    "В информационной базе отсутствует реквизит справочника " +
                    "\"Счетчики\": Реквизит \"Серийный номер\"", errValidate);

                ValidateAttribute(counters, new[] { "Ресурс" },
                    "В информационной базе отсутствует реквизит справочника " +
                    "\"Счетчики\": Реквизит \"Ресурс\"", errValidate);

                ValidateAttribute(counters, objAtrNames,
                    "В информационной базе отсутствует реквизит справочника " +
                    "\"Счетчики\": Реквизит \"ОбъектУчета\"\nДопустимые " +
                    "названия реквизита: " + String.Join(", ", objAtrNames), errValidate);

                ValidateAttribute(counters, numbersNames,
                    "В информационной базе отсутствует реквизит " +
                    "справочника \"Счетчики\": Реквизит \"РазрядностьТабло\"\nДопустимые " +
                    "названия реквизита: " + String.Join(", ", numbersNames), errValidate);

                ValidateAttribute(counters, urlNames,
                    "В информационной базе отсутствует реквизит " +
                    "справочника \"Счетчики\": Реквизит \"URLКамеры\"\nДопустимые " +
                    "названия реквизита: " + String.Join(", ", urlNames), errValidate);
            }

            resource = FindCatalog(metadata, resourceNames);
            if (resource == null)
                errValidate.Add("В информационной базе отсутствует справочник \"Ресурсы\".\n" +
                    "Допустимые названия справочника: " + String.Join(", ", resourceNames));

            _object = FindCatalog(metadata, objCatNames);
            if (_object == null)
            {
                errValidate.Add("В информационной базе отсутствует справочник \"ОбъектыУчета\".\n" +
                    "Допустимые названия справочника: " + String.Join(", ", objCatNames));
            }
            else
            {
                //Атрибуты Объекта учета
                ValidateAttribute(_object, new[] { "Адрес" },
                    "В информационной базе отсутствует реквизит " +
                           "справочника \"ОбъектыУчета\": Реквизит \"Адрес\"", errValidate);
            }

            //Проверка документа
            doc = FindDoc(metadata, new[] { "Показания" });
            if (doc == null)
            {
                errValidate.Add("В информационной базе отсутствует документ \"Показания\"");
            }
            else
            {
                ValidateAttribute(doc, counterAtrNames,
                    "В информационной базе отсутствует реквизит " +
                    "документа \"Показания\": Реквизит \"Счетчик\"\n" +
                    "Допустимые названия реквизита: " + String.Join(", ", counterAtrNames), errValidate);

                ValidateAttribute(doc, valueNames,
                    "В информационной базе отсутствует реквизит " +
                    "документа \"Показания\": Реквизит \"Значение\"\n" +
                    "Допустимые названия реквизита: " + String.Join(", ", valueNames), errValidate);

                ValidateAttribute(doc, probabilityNames,
                    "В информационной базе отсутствует реквизит " +
                    "документа \"Показания\": Реквизит \"ВероятностьРаспознавания\"\n" +
                    "Допустимые названия реквизита: " + String.Join(", ", probabilityNames), errValidate);
            }
        }
        finally
        {
            if (metadata != null)
                Marshal.FinalReleaseComObject(metadata);
            if (counters != null)
                Marshal.FinalReleaseComObject(counters);
            if (resource != null)
                Marshal.FinalReleaseComObject(resource);
            if (_object != null)
                Marshal.FinalReleaseComObject(_object);
            if (doc != null)
                Marshal.FinalReleaseComObject(doc);
        }

        return (errValidate.Count == 0, errValidate);
    }

    private dynamic? FindCatalog(dynamic metadata, string[] names)
    {
        dynamic? catalog = null;
        foreach (string name in names)
        {
            catalog = null;

            try { catalog = metadata.Справочники.Найти(name); }
            catch { continue; }

            if (catalog != null)
                break;
        }

        return catalog;
    }

    private dynamic? FindDoc(dynamic metadata, string[] names)
    {
        dynamic? doc = null;
        foreach (string name in names)
        {
            doc = null;

            try { doc = metadata.Документы.Найти(name); }
            catch { continue; }

            if (doc != null)
                break;
        }

        return doc;
    }

    private void ValidateAttribute(dynamic owner, string[] names,
        string errorMessage, List<string> errors)
    {
        dynamic? attribute = FindAttribute(owner, names);

        if (attribute == null)
            errors.Add(errorMessage);
        else
            Marshal.FinalReleaseComObject(attribute);
    }

    private dynamic? FindAttribute(dynamic catalog, string[] names)
    {
        dynamic? attribute = null;
        foreach (string name in names)
        {
            attribute = null;

            try { attribute = catalog.Реквизиты.Найти(name); }
            catch { continue; }

            if (attribute != null)
                break;
        }

        return attribute;
    }

    private dynamic? GetAttributeValue(dynamic catalog, string[] names, dynamic select)
    {
        dynamic? obj = FindAttribute(catalog, names);
        try
        {
            if (obj != null)
            {
                string objName = obj.Имя;

                object objValue = select.GetType().InvokeMember(objName,
                    System.Reflection.BindingFlags.GetProperty, null, select, null);

                dynamic? objRef = objValue;
                if (objRef != null)
                    return objRef;
            }

            return null;
        }
        finally
        {
            if (obj != null)
                Marshal.FinalReleaseComObject(obj);
        }
    }

    public List<Counter>? GetCounters()
    {
        string[] counterCatNames = {"Счетчики","Счетчик","Счётчики","Счётчик", "ПриборУчета",
                                    "ПриборыУчета","ПриборУчёта","ПриборыУчёта"};
        string[] objAtrNames = { "ОбъектУчета", "ОбъектУчёта", "Помещение" };
        string[] digitNames = { "КоличествоЦифрНаТабло", "ЦифрНаТабло", "Цифры",
                                "Цифр", "РазрядностьТабло" };
        string[] urlNames = { "URLКамеры", "ПутьККамере", "Камера", "URL" };

        List<Counter>? counters = null;

        if (_1CConnection == null)
            return counters;

        dynamic? metadata = null;
        dynamic? catalog = null;
        dynamic? select = null;
        dynamic? catalogs = null;
        dynamic? manager = null;
        dynamic? resource = null;
        dynamic? obj = null;
        dynamic? digits = null;
        dynamic? url = null;
        try
        {
            metadata = _1CConnection.Метаданные;
            if (metadata == null)
                return counters;

            catalog = FindCatalog(metadata, counterCatNames);

            if (catalog != null)
            {
                string catalogName = catalog.Имя;

                catalogs = _1CConnection.Справочники;

                manager = catalogs.GetType().InvokeMember(
                    catalogName,
                    System.Reflection.BindingFlags.GetProperty,
                    null,
                    catalogs,
                    null
                );

                select = manager.Выбрать();

                counters = new List<Counter>();
                while (select.Следующий())
                {
                    Counter current = new Counter();

                    current.Code = select.Код.ToString();
                    current.SerialNumber = select.СерийныйНомер.ToString();
                    current.Name = select.Наименование.ToString();
                    resource = select.Ресурс;
                    if(resource != null)
                    {
                        current.Resource = resource.Наименование.ToString();
                        Marshal.FinalReleaseComObject(resource);
                        resource = null;
                    }
                    obj = GetAttributeValue(catalog, objAtrNames, select);
                    if (obj != null)
                    {
                        current.ObjectAddress = obj.Адрес.ToString();
                        Marshal.FinalReleaseComObject(obj);
                        obj = null;
                    }
                    digits = GetAttributeValue(catalog, digitNames, select);
                    if (digits != null)
                    {
                        current.DigitsCount = Convert.ToInt32(digits);
                        if(Marshal.IsComObject(digits))
                            Marshal.FinalReleaseComObject(digits);
                        digits = null;
                    }
                    url = GetAttributeValue(catalog, urlNames, select);
                    if (url != null)
                    {
                        current.UrlCamera = url.ToString();
                        if(Marshal.IsComObject(url))
                            Marshal.FinalReleaseComObject(url);
                        url = null;
                    }
                    counters.Add(current);
                }
            }

            return counters;
        }
        finally
        {
            if (metadata != null)
                Marshal.FinalReleaseComObject(metadata);
            if (catalog != null)
                Marshal.FinalReleaseComObject(catalog);
            if (select != null)
                Marshal.FinalReleaseComObject(select);
            if (catalogs != null)
                Marshal.FinalReleaseComObject(catalogs);
            if (manager != null)
                Marshal.FinalReleaseComObject(manager);
            if (resource != null)
                Marshal.FinalReleaseComObject(resource);
            if (obj != null)
                Marshal.FinalReleaseComObject(obj);
            if (digits != null)
                Marshal.FinalReleaseComObject(digits);
            if (url != null)
                Marshal.FinalReleaseComObject(url);
        }
    }
}
