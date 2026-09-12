using UnityEngine;
using UnityEditor;

public class LODGroupEditorWindow : EditorWindow
{
    private int treeDetailLevel = 3;
    private int carDetailLevel = 2;
    private int humanDetailLevel = 2;

    private bool createTree = true;
    private bool createCar = true;
    private bool createHuman = true;

    private GameObject parentObject;

    [MenuItem("Engine/Scada Ultimate/Tools/Optimizer/LOD GROUP")]
    public static void ShowWindow()
    {
        GetWindow<LODGroupEditorWindow>("LOD Group Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("LOD Group Item Creator", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // Parent Object Selection
        EditorGUILayout.LabelField("Parent Object", EditorStyles.boldLabel);
        parentObject = EditorGUILayout.ObjectField("Parent", parentObject, typeof(GameObject), true) as GameObject;
        EditorGUILayout.Space();

        // Tree Settings
        EditorGUILayout.LabelField("Tree Settings", EditorStyles.boldLabel);
        createTree = EditorGUILayout.Toggle("Create Tree", createTree);
        if (createTree)
        {
            treeDetailLevel = EditorGUILayout.IntSlider("Tree Detail Levels", treeDetailLevel, 1, 4);
        }
        EditorGUILayout.Space();

        // Car Settings
        EditorGUILayout.LabelField("Car Settings", EditorStyles.boldLabel);
        createCar = EditorGUILayout.Toggle("Create Car", createCar);
        if (createCar)
        {
            carDetailLevel = EditorGUILayout.IntSlider("Car Detail Levels", carDetailLevel, 1, 4);
        }
        EditorGUILayout.Space();

        // Human Settings
        EditorGUILayout.LabelField("Human Settings", EditorStyles.boldLabel);
        createHuman = EditorGUILayout.Toggle("Create Human", createHuman);
        if (createHuman)
        {
            humanDetailLevel = EditorGUILayout.IntSlider("Human Detail Levels", humanDetailLevel, 1, 4);
        }
        EditorGUILayout.Space();
        EditorGUILayout.Space();

        // Create Button
        if (GUILayout.Button("Create LOD Groups", GUILayout.Height(40)))
        {
            CreateLODGroups();
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("This tool will create LOD Groups for selected items. Make sure you have a parent object selected or one will be created.", MessageType.Info);
    }

    private void CreateLODGroups()
    {
        if (parentObject == null)
        {
            parentObject = new GameObject("LODGroupContainer");
            EditorGUIUtility.PingObject(parentObject);
        }

        if (createTree)
        {
            SetupTreeLOD();
        }

        if (createCar)
        {
            SetupCarLOD();
        }

        if (createHuman)
        {
            SetupHumanLOD();
        }

        EditorUtility.DisplayDialog("Success", "LOD Groups created successfully!", "OK");
        Debug.Log("All LOD Groups have been created!");
    }

    private void SetupTreeLOD()
    {
        GameObject treeGO = new GameObject("Tree");
        treeGO.transform.SetParent(parentObject.transform);
        treeGO.transform.localPosition = Vector3.zero;

        LODGroup lodGroup = treeGO.AddComponent<LODGroup>();

        LOD[] lods = new LOD[treeDetailLevel];

        for (int i = 0; i < treeDetailLevel; i++)
        {
            GameObject lodObj = CreateChildObject(treeGO, $"Tree_LOD{i}");
            AddMeshRenderer(lodObj, $"Tree LOD {i}");

            float screenCoverage = 1f - (i / (float)treeDetailLevel);
            lods[i] = new LOD(screenCoverage, new Renderer[] { lodObj.GetComponent<Renderer>() });
        }

        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();

        Debug.Log($"Tree LOD Group created with {treeDetailLevel} levels");
    }

    private void SetupCarLOD()
    {
        GameObject carGO = new GameObject("Car");
        carGO.transform.SetParent(parentObject.transform);
        carGO.transform.localPosition = Vector3.zero;

        LODGroup lodGroup = carGO.AddComponent<LODGroup>();

        LOD[] lods = new LOD[carDetailLevel];

        for (int i = 0; i < carDetailLevel; i++)
        {
            GameObject lodObj = CreateChildObject(carGO, $"Car_LOD{i}");
            AddMeshRenderer(lodObj, $"Car LOD {i}");

            float screenCoverage = 1f - (i / (float)carDetailLevel);
            lods[i] = new LOD(screenCoverage, new Renderer[] { lodObj.GetComponent<Renderer>() });
        }

        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();

        Debug.Log($"Car LOD Group created with {carDetailLevel} levels");
    }

    private void SetupHumanLOD()
    {
        GameObject humanGO = new GameObject("Human");
        humanGO.transform.SetParent(parentObject.transform);
        humanGO.transform.localPosition = Vector3.zero;

        LODGroup lodGroup = humanGO.AddComponent<LODGroup>();

        LOD[] lods = new LOD[humanDetailLevel];

        for (int i = 0; i < humanDetailLevel; i++)
        {
            GameObject lodObj = CreateChildObject(humanGO, $"Human_LOD{i}");
            AddMeshRenderer(lodObj, $"Human LOD {i}");

            float screenCoverage = 1f - (i / (float)humanDetailLevel);
            lods[i] = new LOD(screenCoverage, new Renderer[] { lodObj.GetComponent<Renderer>() });
        }

        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();

        Debug.Log($"Human LOD Group created with {humanDetailLevel} levels");
    }

    private GameObject CreateChildObject(GameObject parent, string name)
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(parent.transform);
        child.transform.localPosition = Vector3.zero;
        return child;
    }

    private void AddMeshRenderer(GameObject obj, string meshName)
    {
        MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Standard"));

        MeshFilter meshFilter = obj.AddComponent<MeshFilter>();
        meshFilter.mesh = CreatePrimitive(meshName);
    }

    private Mesh CreatePrimitive(string primitiveType)
    {
        GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh mesh = primitive.GetComponent<MeshFilter>().mesh;
        DestroyImmediate(primitive);
        return mesh;
    }
}