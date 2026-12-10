using UnityEngine;
using UnityEditor;

public class HangarGenerator : EditorWindow
{
    [MenuItem("Tools/Generar Escenari Repte 4")]
    public static void BuildHangar()
    {
        // Neteja si ja existia
        GameObject old = GameObject.Find("Hangar_Repte4");
        if (old != null) DestroyImmediate(old);

        GameObject root = new GameObject("Hangar_Repte4");

        // Materials fidels a la imatge
        Material matWall = CreateMat("Mat_Wall", new Color(0.22f, 0.25f, 0.28f));
        Material matFloor = CreateMat("Mat_Floor", new Color(0.45f, 0.50f, 0.55f));
        Material matCorrosive = CreateMat("Mat_Corrosive", new Color(0.55f, 0.20f, 0.65f));
        Material matDoor = CreateMat("Mat_Door", new Color(0.85f, 0.20f, 0.20f));
        Material matDrone = CreateMat("Mat_Drone", new Color(0.10f, 0.85f, 0.90f));
        Material matTarget = CreateMat("Mat_Target", new Color(1.0f, 0.80f, 0.15f));

        // 1. SÒLS (Walkable base)
        GameObject floors = new GameObject("01_Floors");
        floors.transform.parent = root.transform;

        // Sala Inici (Punt A - Baix Esquerra)
        CreateBox("Floor_StartRoom", new Vector3(-8, 0, -6), new Vector3(6, 0.5f, 6), matFloor, floors.transform);
        // Passadís Llarg (Esquerra i Dalt - Cost Normal 1)
        CreateBox("Floor_LongCorridor_Left", new Vector3(-9, 0, 2), new Vector3(4, 0.5f, 10), matFloor, floors.transform);
        CreateBox("Floor_LongCorridor_Top", new Vector3(-2, 0, 6), new Vector3(14, 0.5f, 4), matFloor, floors.transform);
        // Passarel·la Elevada (Dalt Dreta - Desnivell Y = 2.5)
        CreateBox("Floor_HighPlatform", new Vector3(8.5f, 2.5f, 5.5f), new Vector3(7, 0.5f, 5), matFloor, floors.transform);
        // Sala Destí (Punt B - Dreta Inferior)
        CreateBox("Floor_TargetRoom", new Vector3(9, 0, -2), new Vector3(6, 0.5f, 6), matFloor, floors.transform);

        // 2. ZONA CORROSIVA (Passadís curt central - Per a la Tasca 1)
        GameObject corrosive = CreateBox("CorrosiveZone_Floor", new Vector3(0, 0.02f, -3.5f), new Vector3(10, 0.5f, 7), matCorrosive, root.transform);

        // 3. MURS EXTERIORS I INTERIORS (Per separar les rutes)
        GameObject walls = new GameObject("02_Walls");
        walls.transform.parent = root.transform;

        // Perímetre exterior
        CreateBox("Wall_Outer_Left", new Vector3(-11.5f, 1.5f, -1), new Vector3(1, 3, 18), matWall, walls.transform);
        CreateBox("Wall_Outer_Top", new Vector3(0.5f, 1.5f, 8.5f), new Vector3(25, 3, 1), matWall, walls.transform);
        CreateBox("Wall_Outer_Bottom", new Vector3(0.5f, 1.5f, -9.5f), new Vector3(25, 3, 1), matWall, walls.transform);
        CreateBox("Wall_Outer_Right", new Vector3(12.5f, 1.5f, -1), new Vector3(1, 3, 18), matWall, walls.transform);

        // Illa central que separa el Passadís Llarg de la Zona Corrosiva
        CreateBox("Wall_Inner_Island1", new Vector3(-6.5f, 1.5f, 0.5f), new Vector3(1, 3, 7), matWall, walls.transform);
        CreateBox("Wall_Inner_Island2", new Vector3(-1.5f, 1.5f, 3.5f), new Vector3(11, 3, 1), matWall, walls.transform);
        // Mur que obliga a pujar o envoltar cap al destí
        CreateBox("Wall_Divider_Right", new Vector3(5.5f, 1.5f, 1.5f), new Vector3(1, 3, 7), matWall, walls.transform);

        // 4. PORTA BLINDADA MÒBIL (Al passadís llarg - Per a la Tasca 2)
        GameObject door = CreateBox("BlastDoor", new Vector3(-9, 1.5f, -2.5f), new Vector3(3.8f, 2.5f, 0.5f), matDoor, root.transform);
        // La deixem oberta inicialment (desplaçada cap a l'esquerra)
        door.transform.position = new Vector3(-12.5f, 1.5f, -2.5f);

        // 5. DRON I PUNT DESTÍ
        GameObject drone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        drone.name = "SecurityDrone";
        drone.transform.position = new Vector3(-8, 1.0f, -6);
        drone.transform.localScale = new Vector3(1.2f, 0.4f, 1.2f);
        drone.GetComponent<Renderer>().sharedMaterial = matDrone;
        drone.transform.parent = root.transform;

        GameObject target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        target.name = "TargetPoint_B";
        target.transform.position = new Vector3(9, 0.8f, -2);
        target.GetComponent<Renderer>().sharedMaterial = matTarget;
        target.transform.parent = root.transform;
        DestroyImmediate(target.GetComponent<Collider>());

        // 6. CÀMERA ISOMÈTRICA COM LA IMATGE
        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(-1, 22, -16);
            Camera.main.transform.rotation = Quaternion.Euler(52, 0, 0);
        }

        Selection.activeGameObject = root;
        Debug.Log("Escenari Repte 4 generat correctament!");
    }

    static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = mat;
        obj.transform.parent = parent;
        return obj;
    }

    static Material CreateMat(string name, Color color)
    {
        // Provem primer el shader d'URP; si no existeix (projecte 3D clàssic), fem servir Standard
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }
}