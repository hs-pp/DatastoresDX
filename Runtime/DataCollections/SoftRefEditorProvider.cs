#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using Object = UnityEngine.Object;

namespace DatastoresDX.Runtime.DataCollections
{
    /// <summary>
    /// Loads SoftRefs from the AssetDatabase in editor. Goes through the ResourceManager so handles are shared,
    /// counted and finish later like in builds, without needing an Addressables build or group entries.
    /// Adds the delay set in SoftRefSimulation.
    /// </summary>
    internal class SoftRefEditorProvider : ResourceProviderBase
    {
        public static string Id => typeof(SoftRefEditorProvider).FullName;

        // Checked on every load since the ResourceManager can be rebuilt between play sessions.
        public static void Register()
        {
            IList<IResourceProvider> providers = Addressables.ResourceManager.ResourceProviders;
            foreach (IResourceProvider provider in providers)
            {
                if (provider is SoftRefEditorProvider)
                {
                    return;
                }
            }
            providers.Add(new SoftRefEditorProvider());
        }

        public override void Provide(ProvideHandle provideHandle)
        {
            new LoadOperation(provideHandle).Start();
        }

        private class LoadOperation
        {
            private ProvideHandle m_handle;
            private bool m_isDone;

            public LoadOperation(ProvideHandle handle)
            {
                m_handle = handle;
            }

            public void Start()
            {
                m_handle.SetWaitForCompletionCallback(() =>
                {
                    Complete();
                    return true;
                });

                // Outside play mode there's nothing to simulate.
                if (!Application.isPlaying)
                {
                    Complete();
                    return;
                }

                WaitThenComplete(SoftRefSimulation.PickDelay());
            }

            // Even with no delay this waits a frame, so callers always resume after a wait.
            // Unscaled so pausing or a time scale doesn't stretch loads.
            private async void WaitThenComplete(float delay)
            {
                float endTime = Time.unscaledTime + delay;
                try
                {
                    do
                    {
                        await Awaitable.NextFrameAsync(Application.exitCancellationToken);
                    }
                    while (Time.unscaledTime < endTime);
                }
                catch (OperationCanceledException)
                {
                    // Play mode ended and Addressables threw away its ResourceManager, so there's nothing to finish.
                    return;
                }
                Complete();
            }

            private void Complete()
            {
                if (m_isDone)
                {
                    return;
                }
                m_isDone = true;

                string path = m_handle.Location.InternalId;
                Object asset = AssetDatabase.LoadAssetAtPath(path, m_handle.Type);
                m_handle.Complete(asset, asset != null,
                    asset == null ? new Exception($"SoftRef: couldn't load a {m_handle.Type.Name} at {path}.") : null);
            }
        }
    }
}
#endif
