using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Menú: AnatomyXR > Montar escena Día 1
// Crea el suelo, el cubo con la esfera hija, una luz de punto y los materiales Hueso y Piel,
// y guarda la escena. Se puede ejecutar varias veces: borra lo anterior antes de crearlo.
[InitializeOnLoad]
public static class MontarEscenaDia1
{
    const string CarpetaMateriales = "Assets/Materials";

    // Al cargar Unity: si la escena abierta no tiene el cubo, la monta sola (una única vez).
    static MontarEscenaDia1()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool("AnatomyXR_Dia1_Revisado", false)) return;
            SessionState.SetBool("AnatomyXR_Dia1_Revisado", true);

            if (GameObject.Find("Cube") == null)
                Montar();
        };
    }

    [MenuItem("AnatomyXR/Montar escena Día 1")]
    public static void Montar()
    {
        // 1. Materiales
        Material hueso = ObtenerMaterial("Hueso");
        hueso.SetColor("_BaseColor", new Color(0.93f, 0.89f, 0.80f, 1f)); // blanco hueso
        hueso.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(hueso);

        Material piel = ObtenerMaterial("Piel");
        piel.SetColor("_BaseColor", new Color(0.96f, 0.72f, 0.66f, 80f / 255f)); // rosado, alfa 80
        piel.SetFloat("_Smoothness", 0.3f);
        HacerTransparente(piel);
        EditorUtility.SetDirty(piel);

        AssetDatabase.SaveAssets();

        // 2. Borrar objetos de una ejecución anterior
        foreach (string nombre in new[] { "Suelo", "Cube", "Point Light" })
        {
            GameObject viejo = GameObject.Find(nombre);
            if (viejo != null) Object.DestroyImmediate(viejo);
        }

        // 3. Suelo
        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.name = "Suelo";
        suelo.transform.position = Vector3.zero;
        suelo.transform.localScale = new Vector3(3f, 1f, 3f);

        // 4. Cubo (padre) con material Hueso
        GameObject cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubo.name = "Cube";
        cubo.transform.position = new Vector3(0f, 1f, 0f);
        cubo.GetComponent<Renderer>().sharedMaterial = hueso;

        // 5. Esfera (hija del cubo) con material Piel
        GameObject esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        esfera.name = "Sphere";
        esfera.transform.position = new Vector3(2f, 1f, 0f);
        esfera.transform.SetParent(cubo.transform, true); // true = conserva su posición en el mundo
        esfera.GetComponent<Renderer>().sharedMaterial = piel;

        // 6. Luz de punto naranja
        GameObject luzGO = new GameObject("Point Light");
        luzGO.transform.position = new Vector3(1f, 2f, -1f);
        Light luz = luzGO.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.6f, 0.25f);
        luz.intensity = 3f;
        luz.range = 6f;

        // 7. Guardar la escena
        Selection.activeGameObject = cubo;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("Escena del Día 1 montada y guardada.");
    }

    static Material ObtenerMaterial(string nombre)
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMateriales))
            AssetDatabase.CreateFolder("Assets", "Materials");

        string ruta = $"{CarpetaMateriales}/{nombre}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, ruta);
        }
        return mat;
    }

    // Lo mismo que poner "Surface Type = Transparent" en el Inspector
    static void HacerTransparente(Material mat)
    {
        mat.SetFloat("_Surface", 1f);   // 0 = Opaque, 1 = Transparent
        mat.SetFloat("_Blend", 0f);     // Alpha
        mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0f);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.renderQueue = (int)RenderQueue.Transparent;
        mat.SetShaderPassEnabled("DepthOnly", false);
        mat.SetShaderPassEnabled("ShadowCaster", false);
    }
}
