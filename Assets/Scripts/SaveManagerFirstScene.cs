using System.IO;
using UnityEngine;
using StarterAssets;
using Unity.VisualScripting;

[System.Serializable]
public class PlayerSaveData
{
    public Vector3 PlayerPosition;
    public bool isStartDiolodueFinished = false;
    public bool isRadioPicked = false;

    public bool isKeyCerkowPick = false;
}



public class SaveManagerFirstScene : MonoBehaviour
{
    public GameObject player;
    FirstPersonController fpc;
    string path;
    PlayerSaveData playerSaveData = new PlayerSaveData();

    [Header("Start Dialogue")]
    public GameObject StartDialogue;

    [Header("Radio")]
    public GameObject RadioObject;
    public GameObject RadioDiologueObject;
    public GameObject RadioInHeand;
    [Header("Контроль/Cборc")]
    public bool resetSaves = false;

    [Header("ключ от церкви")]
    public GameObject door;
    public GameObject keyForCerkow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        path = Application.persistentDataPath + "/data.json";
        print(path);

        fpc = player.GetComponent<FirstPersonController>();

        if (resetSaves)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        LoadData();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            SaveData();
        }
    }
    public void SaveData()
    {
        //Возмём всё нужное
        //сериализация данных
        playerSaveData.PlayerPosition = player.transform.position;
        //создаём строки JSON
        string json = JsonUtility.ToJson(playerSaveData, true);
        //записываем в файл
        File.WriteAllText(path, json);
        print("Данные сохранены");
    }
    public void LoadData()
    {
        //Десериализация
        if (File.Exists(path))
        {
            //Файл существует
            //Загрузить строку Json
            string json = File.ReadAllText(path);
            //Переоброзовать её в объект
            playerSaveData = JsonUtility.FromJson<PlayerSaveData>(json);
            //применить загружённые данные
            
        }
        else
        {
            LoadFaultData();
        }
        if(playerSaveData.isStartDiolodueFinished)
        {
            StartDialogue.SetActive(false);
            ActivateFPC();
        }
        else
        {
            StartDialogue.SetActive(true);
        }

        if (playerSaveData.isRadioPicked)
        {
            RadioObject.SetActive(false);
            RadioDiologueObject.SetActive(false);
            RadioInHeand.SetActive(true);
        }
        if (playerSaveData.isKeyCerkowPick)
        {
            door.SetActive(true);
            keyForCerkow.SetActive(false);
        }
        player.transform.position = playerSaveData.PlayerPosition;
    }
    public void LoadFaultData()
    {
        playerSaveData.PlayerPosition = new Vector3(457, 28, 134);
        playerSaveData.isStartDiolodueFinished = false;
        playerSaveData.isRadioPicked = false;
        playerSaveData.isKeyCerkowPick = false;
    }
    public void FinishStartDialogue()
    {
        playerSaveData.isStartDiolodueFinished = true;
    }
        public void ActivateFPC()
    {
        fpc.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void FinishRadioPick()
    {
        playerSaveData.isRadioPicked = true;
    }
    public void FinishKeyCerkowPick()
    {
        playerSaveData.isKeyCerkowPick = true;
    }
}
