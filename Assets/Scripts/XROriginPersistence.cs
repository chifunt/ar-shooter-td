using UnityEngine;

public class XROriginPersistence : MonoBehaviour
{
    [SerializeField] private bool persistAcrossScenes;

    private static XROriginPersistence instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
