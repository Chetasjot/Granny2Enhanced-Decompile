using UnityEngine;

public class TouchControls : MonoBehaviour
{
#if UNITY_ANDROID
	void OnGUI() => Input.Draw();
#endif
}
