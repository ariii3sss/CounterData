using CounterData.Models;
using System.Collections.Generic;

namespace CounterData.Services.Interfaces;

public interface IDataBaseService
{
    (bool isSuccess, string errConnect) Connect(string dbPath);
    void Disconnect();
    (bool isSuccess, List<string> errValidate) ValidateConfig();

    List<Counter>? GetCounters();
}
