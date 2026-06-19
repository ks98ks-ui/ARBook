using System.Collections.Generic; //
using UnityEngine;
using UnityEngine.XR.ARFoundation; //
using UnityEngine.XR.ARSubsystems; //

public class ImageTracker : MonoBehaviour
{
     ARTrackedImageManager manager; //
    [SerializeField] List<string> listName; //
    [SerializeField] List<GameObject> listAnimal; //
    string currentVisibleName;
    //arr 동일한 데이터타입의 요소들이 메모리상에 연속적으로 나열 
    //list 크기가 동적으로 변할수 있는 자료

    Dictionary<string, GameObject> dictPrefab = new(); //
    Dictionary<string, GameObject> dictSpawn = new(); //dict = 키와 값의 쌍으로 데이터를 저장
    ConstellationUIController uiController;
    void Awake()
    {
        manager = FindFirstObjectByType<ARTrackedImageManager>(); //
        uiController = FindFirstObjectByType<ConstellationUIController>();
        for (int i =0; i<listName.Count; i++) //
        {
            dictPrefab[listName[i]] = listAnimal[i]; // 
        }
    }

    void SpwanCharacter(ARTrackedImage img)
    {
        string name = img.referenceImage.name;
        if (!dictPrefab.ContainsKey(name)) return;
        if (dictPrefab[name] == null) return;

        var go = Instantiate(dictPrefab[name], img.transform);
        go.transform.localPosition = Vector3.zero;

        if (name == "UrsaMajor")
        {
            go.transform.localScale = Vector3.one * 0.1f;
            go.transform.localPosition = new Vector3(0f, 0f, 0.05f);
        }

        dictSpawn[name] = go;
    }

    void UpdateCharacter(ARTrackedImage img)
    {
        string name = img.referenceImage.name;
        bool active = img.trackingState == TrackingState.Tracking;

        if (dictSpawn.ContainsKey(name) && dictSpawn[name] != null)
        {
            dictSpawn[name].SetActive(active);
        }

        if (active)
        {
            currentVisibleName = name;
            uiController.ShowConstellationUI(name, img.transform);
        }
        else if (currentVisibleName == name)
        {
            currentVisibleName = null;
            uiController.HideConstellationUI();
        }
    }

    void HideCharacter(ARTrackedImage img)
    {
        string name = img.referenceImage.name;

        if (dictSpawn.ContainsKey(name) && dictSpawn[name] != null)
        {
            dictSpawn[name].SetActive(false);
        }

        if (currentVisibleName == name)
        {
            currentVisibleName = null;
            uiController.HideConstellationUI();
        }
    }

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var img in args.added)
        {
            SpwanCharacter(img);
            UpdateCharacter(img);
        }

        foreach (var img in args.updated)
            UpdateCharacter(img);

        foreach (var img in args.removed)
            HideCharacter(img.Value);
    }

    void OnEnable() //Awake 다음실행
    {
        manager.trackablesChanged.AddListener(OnChanged);
    }

    void OnDisable()
    {
        manager.trackablesChanged.RemoveListener(OnChanged);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
