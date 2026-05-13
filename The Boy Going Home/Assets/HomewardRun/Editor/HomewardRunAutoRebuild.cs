using UnityEditor;

namespace HomewardRun.Editor
{
    [InitializeOnLoad]
    public static class HomewardRunAutoRebuild
    {
        const string RebuildKey = "HomewardRun.AutoRebuild.PolishV2";

        static HomewardRunAutoRebuild()
        {
            EditorApplication.delayCall += RunOnce;
        }

        static void RunOnce()
        {
            if (EditorPrefs.GetBool(RebuildKey, false))
            {
                return;
            }

            EditorPrefs.SetBool(RebuildKey, true);
            HomewardRunSceneBuilder.BuildScene();
        }
    }
}
