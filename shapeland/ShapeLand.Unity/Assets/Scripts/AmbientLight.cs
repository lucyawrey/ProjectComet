using UnityEngine;
using UnityEngine.Rendering;

namespace ShapeLand.Client
{
    internal static class AmbientLight
    {
        // Unity 7.0.0b2 works out the first scene's ambient light before URP turns off its division by pi, so it's
        // about three times too dark until it's worked out again.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RefreshWithPipeline()
        {
            RenderPipelineManager.activeRenderPipelineCreated -= DynamicGI.UpdateEnvironment;
            RenderPipelineManager.activeRenderPipelineCreated += DynamicGI.UpdateEnvironment;
        }
    }
}
