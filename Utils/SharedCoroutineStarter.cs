using UnityEngine;

public class CameraCoroutineHost : MonoBehaviour {
	static MonoBehaviour _instance = null;
	public static MonoBehaviour instance => _instance ??= new GameObject().AddComponent<CameraCoroutineHost>();

	void Awake() {
		GameObject.DontDestroyOnLoad(gameObject);
	}
}
