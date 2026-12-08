using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UniStorm.Utility
{
    public static class RendererFeatureCheck
    {
        public static void Check()
        {
            if (!Application.isPlaying) return;

            var pipeline = GraphicsSettings.currentRenderPipeline
                as UniversalRenderPipelineAsset;

            if (pipeline == null) return;

            var renderer = pipeline.scriptableRenderer;

            for (int i = 0; i < pipeline.rendererDataList.Length; i++)
            {
                var data = pipeline.rendererDataList[i];

                if (data == null || pipeline.GetRenderer(i) != renderer)
                    continue;

                foreach (var feature in data.rendererFeatures)
                {
                    if (feature is UniStormCloudsRendererFeature)
                        return;
                }

                break;
            }

            Debug.LogError("UniStorm's Renderer Features were not detected. To add them, exit Playmode and go to Window>UniStorm>Add URP Renderer Features");
        }
    }
}