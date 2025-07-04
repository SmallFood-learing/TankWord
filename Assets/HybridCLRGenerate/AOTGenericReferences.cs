using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"UniTask.dll",
		"YooAsset.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<DLCYooInitialization.<DLCCreateDowner>d__16>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<DLCYooInitialization.<DLCInitializeManifest>d__15>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<DLCYooInitialization.<DLCInitializePackage>d__13>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<DLCYooInitialization.<DLCInitializeVersion>d__14>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<DLCYooInitialization.<Initialize>d__12>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<DLCYooInitialization.<DLCCreateDowner>d__16>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<DLCYooInitialization.<DLCInitializeManifest>d__15>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<DLCYooInitialization.<DLCInitializePackage>d__13>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<DLCYooInitialization.<DLCInitializeVersion>d__14>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<DLCYooInitialization.<Initialize>d__12>
	// Cysharp.Threading.Tasks.ITaskPoolNode<object>
	// Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit>
	// Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object>
	// System.Action<object>
	// System.Func<int>
	// }}

	public void RefMethods()
	{
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,DLCYooInitialization.<DLCCreateDowner>d__16>(Cysharp.Threading.Tasks.UniTask.Awaiter&,DLCYooInitialization.<DLCCreateDowner>d__16&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,DLCYooInitialization.<DLCInitializeManifest>d__15>(Cysharp.Threading.Tasks.UniTask.Awaiter&,DLCYooInitialization.<DLCInitializeManifest>d__15&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,DLCYooInitialization.<DLCInitializePackage>d__13>(Cysharp.Threading.Tasks.UniTask.Awaiter&,DLCYooInitialization.<DLCInitializePackage>d__13&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,DLCYooInitialization.<DLCInitializeVersion>d__14>(Cysharp.Threading.Tasks.UniTask.Awaiter&,DLCYooInitialization.<DLCInitializeVersion>d__14&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,DLCYooInitialization.<Initialize>d__12>(Cysharp.Threading.Tasks.UniTask.Awaiter&,DLCYooInitialization.<Initialize>d__12&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.YieldAwaitable.Awaiter,DLCYooInitialization.<DLCCreateDowner>d__16>(Cysharp.Threading.Tasks.YieldAwaitable.Awaiter&,DLCYooInitialization.<DLCCreateDowner>d__16&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.YieldAwaitable.Awaiter,DLCYooInitialization.<DLCInitializeManifest>d__15>(Cysharp.Threading.Tasks.YieldAwaitable.Awaiter&,DLCYooInitialization.<DLCInitializeManifest>d__15&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.YieldAwaitable.Awaiter,DLCYooInitialization.<DLCInitializePackage>d__13>(Cysharp.Threading.Tasks.YieldAwaitable.Awaiter&,DLCYooInitialization.<DLCInitializePackage>d__13&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.YieldAwaitable.Awaiter,DLCYooInitialization.<DLCInitializeVersion>d__14>(Cysharp.Threading.Tasks.YieldAwaitable.Awaiter&,DLCYooInitialization.<DLCInitializeVersion>d__14&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<DLCYooInitialization.<DLCCreateDowner>d__16>(DLCYooInitialization.<DLCCreateDowner>d__16&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<DLCYooInitialization.<DLCInitializeManifest>d__15>(DLCYooInitialization.<DLCInitializeManifest>d__15&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<DLCYooInitialization.<DLCInitializePackage>d__13>(DLCYooInitialization.<DLCInitializePackage>d__13&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<DLCYooInitialization.<DLCInitializeVersion>d__14>(DLCYooInitialization.<DLCInitializeVersion>d__14&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<DLCYooInitialization.<Initialize>d__12>(DLCYooInitialization.<Initialize>d__12&)
		// Cysharp.Threading.Tasks.UniTask.Awaiter Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<object>(object)
		// YooAsset.AssetHandle YooAsset.ResourcePackage.LoadAssetAsync<object>(string,uint)
	}
}