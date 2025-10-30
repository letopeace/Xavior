using IDosGames;
using IDosGames.ClientModels;
using UnityEngine;

public class SaveData : MonoBehaviour
{
    public static SaveData instance;

    [SerializeField] private Transform playerPos;
    [SerializeField] private Transform headRot;
    [SerializeField] private AreaSwitcher switcher1, switcher2, switcher3;
    [SerializeField] private GetWand1 wand;

    public int currentStage = 0;

    public bool isSaving = false;

    public float cd = 120;
    private float time = 0;

	private void OnEnable()
	{
        if (instance == null)
        { 
            instance = this; 
        }
        else if (instance != this)
        {
            Destroy(this);
        }
	}

	private void Start()
	{
        Load();	
	}

	private void Update()
	{
        time += Time.deltaTime;
        if (time > cd)
        {
            time = 0;
            Save();
        }
	}

	public void Save()
    {
        PlayerCameraRotation pcr = headRot.GetComponent<PlayerCameraRotation>();


		Data data = new Data {
            positon = playerPos.position,
            rotation = new Vector3(pcr.x, pcr.y),
            stage = (Stage)currentStage
        };
        string json = JsonUtility.ToJson(data);
        Debug.Log($"Save Json: {json}");
		isSaving = true;
		UserDataService.UpdateCustomUserData("Data", json);

	}

    public void Load()
    {

        int saving = PlayerPrefs.GetInt("Restart", 0);
        if (saving == 1)
        {
            PlayerPrefs.SetInt("Restart", 0);
            return;
        }


		string json = UserDataService.GetCachedCustomUserData("Data");
        Debug.Log($"Loaded Json: {json}");
		Debug.Log($"Loaded Json2: {UserDataService.GetCachedCustomUserData("Data")}");

		if ( json == null || json == "" )
        {
            Debug.LogWarning("Loading Failed");
        }
        else
		{
			Data data = JsonUtility.FromJson<Data>(json);

			playerPos.position = data.positon;
            PlayerCameraRotation pcr = headRot.GetComponent<PlayerCameraRotation>();
            pcr.x = data.rotation.x;
            pcr.y = data.rotation.y;

			SetStage(data.stage);
		}

    }

    private void SetStage(Stage stage)
    {
        switch ((int)stage)
        {
            case 0:
                break;

            case 1:
                wand.Use();
				switcher1.Switch();
                break;

            case 2:
				wand.Use();
				switcher1.Switch();
				switcher2.Switch();
				break;

            case 3:
				wand.Use();
				switcher1.Switch();
				switcher2.Switch();
				switcher3.Switch();
				break;
        }
    }

    public void EndSave()
    {
        isSaving = false;
    }
}

public class Data
{
    public Vector3 positon;
    public Vector3 rotation;
    public Stage stage;
}

public enum Stage
{
    First,
    Second,
    Third,
    Forth
}