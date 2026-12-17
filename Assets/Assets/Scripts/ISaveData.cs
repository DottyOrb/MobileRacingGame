using UnityEngine;

public interface ISaveData
{
    void DataLoad(SaveData data);
    void DataSave(ref SaveData data);
}
