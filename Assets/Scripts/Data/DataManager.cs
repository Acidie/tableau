using DG.Tweening.Plugins.Core.PathCore;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;


[System.Serializable]
public class DataManager
{
    private static DataManager _instance;
    public static DataManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new DataManager();
            }
            return _instance;
        }
    }

    //public void Save()
    //{
    //    Debug.Log($"Path: {Acidie_IO.GetPath()}");
    //}
    //public Data data;
    public int lastPersonalId = -1;
    public int lastPersonId = -1;
    public List<PersonData> personDatas = new();
    public List<PersonalData> personalDatas = new();

    public List<PersonData> GetPersonDatas()
    {
        return personDatas;
    }

    public List<PersonalData> GetPersonalDatas() => personalDatas;

    #region Person
    public void AddPerson(PersonData person)
    {
        person.id = lastPersonId++;
        personDatas.Add(person);

        TableManager.Instance.AddPerson(person, Gui.DataActionType.Create);

        Save();
    }

    public void RemovePerson(PersonData person)
    {
        PersonData data = personDatas.Find((e) => e.id == person.id);
        personDatas.Remove(data);

        TableManager.Instance.AddPerson(person,Gui.DataActionType.Delete);

        Save();
    }

    public void UpdatePerson(PersonData person)
    {
        var data = personDatas.FindIndex((e) => e.id == person.id);
        personDatas[data] = person;

        TableManager.Instance.AddPerson(person, Gui.DataActionType.Update);

        Save();
    }
    #endregion

    #region Personal
    public void AddPersonal(PersonalData personal)
    {
        personal.id = lastPersonalId++;
        personalDatas.Add(personal);

        TableManager.Instance.AddPersonal(personal, Gui.DataActionType.Create);

        Save();
    }

    public void RemovePersonal(PersonalData personal)
    {
        PersonalData data = personalDatas.Find((e)=>e.id == personal.id);
        personalDatas.Remove(data);

        TableManager.Instance.AddPersonal(personal, Gui.DataActionType.Delete);

        Save();
    }

    public void UpdatePersonal(PersonalData personal)
    {
        var data = personalDatas.FindIndex((e) => e.id == personal.id);
        personalDatas[data] = personal;

        TableManager.Instance.AddPersonal(personal, Gui.DataActionType.Update);

        Save();
    }
    #endregion

    public void FromJson(string content)
    {
        JsonUtility.FromJsonOverwrite(content, this);
    }

    public string ToJson()
    {
        return JsonUtility.ToJson(this);
    }

    public void Load()
    {
        
    }

    public void Save()
    {
        Acidie_IO.Save(JsonUtility.ToJson(this));
    }
}

[System.Serializable]
public class Data
{
    public int lastPersonalId = -1;
    public int lastPersonId = -1;
    public List<PersonData> personDatas = new();
    public List<PersonalData> personalDatas = new();
}

[System.Serializable]
public class PersonData
{
    public string name;
    public bool special;
    public int id;

    public PersonData(string name, bool special)
    {
        this.name = name;
        this.special = special;
    }
}

[System.Serializable]
public class PersonalData
{
    public string name;
    public Color color;
    public int id;

    public PersonalData(string name, Color color)
    {
        this.name = name;
        this.color = color;
    }
}

public static class Acidie_IO
{
    private static string filePath = $"{Application.persistentDataPath}/qwerty.json";
    //private static FileInfo info = new(filePath);

    public static string GetPath()
    {
        return filePath;
    }

    [RuntimeInitializeOnLoadMethod]
    private static void RuntimeInitialize()
    {
        Debug.Log($"{filePath}");

        if (!File.Exists(filePath))
        {
            using (var fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(DataManager.Instance.ToJson());
                //fs.Write(DataManager.Instance.ToJson());
            }
            //File.Create(filePath);
            
            //DataManager.Instance.Save();
        }
        else
        {
            //string json = File.ReadAllText(filePath);
            byte[] bytes = File.ReadAllBytes(filePath);
            string json = Encoding.UTF8.GetString(bytes);
            DataManager.Instance.FromJson(json);
        }
    }

    public static void Save(string json)
    {
        //File.WriteAllText(filePath, json);
        Debug.Log($"<color=red>{json}</color>");
        using (var fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
        {
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            //fs.Write(DataManager.Instance.ToJson());
            fs.Write(bytes, 0, bytes.Length);
        }

        Debug.Log($"<color=green>Saved!</color>");
    }
}