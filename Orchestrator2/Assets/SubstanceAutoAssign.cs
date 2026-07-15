using UnityEngine;
using UnityEditor;
using System.IO;

public class SubstanceAutoAssign
{
    [MenuItem("Tools/Substance/Auto Assign HDRP Materials")]
    static void Assign()
    {
        var hdrpShader = Shader.Find("HDRP/Lit");

        string[] matGUIDs = AssetDatabase.FindAssets("t:Material");
        string[] texGUIDs = AssetDatabase.FindAssets("t:Texture2D");

        foreach (string matGuid in matGUIDs)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(
                AssetDatabase.GUIDToAssetPath(matGuid));

            if (mat == null)
                continue;

            if (hdrpShader != null)
                mat.shader = hdrpShader;

            string matName = mat.name;

            foreach (string texGuid in texGUIDs)
            {
                string texPath = AssetDatabase.GUIDToAssetPath(texGuid);
                string file = Path.GetFileNameWithoutExtension(texPath);

                // Match "_MaterialName_"
                if (!file.Contains("_" + matName + "_"))
                    continue;

                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);

                if (file.EndsWith("_BaseMap"))
                {
                    mat.SetTexture("_BaseColorMap", tex);
                }
                else if (file.EndsWith("_MaskMap"))
                {
                    mat.SetTexture("_MaskMap", tex);
                }
                else if (file.EndsWith("_Normal"))
                {
                    TextureImporter importer =
                        (TextureImporter)AssetImporter.GetAtPath(texPath);

                    if (importer.textureType != TextureImporterType.NormalMap)
                    {
                        importer.textureType = TextureImporterType.NormalMap;
                        importer.SaveAndReimport();
                    }

                    tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);

                    mat.EnableKeyword("_NORMALMAP");
                    mat.SetTexture("_NormalMap", tex);
                }
                else if (file.EndsWith("_Emissive"))
                {
                    mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
                    mat.SetTexture("_EmissiveColorMap", tex);
                }
            }

            EditorUtility.SetDirty(mat);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Finished assigning HDRP textures.");
    }
}