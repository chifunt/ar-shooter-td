using System.Collections.Generic;
using UnityEngine;

public class GameAudio : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip playerShootClip;
    [SerializeField] private AudioClip towerPlaceClip;
    [SerializeField] private AudioClip playerDamagedClip;
    [SerializeField] private AudioClip playerDeathClip;
    [SerializeField] private AudioClip towerShootClip;
    [SerializeField] private AudioClip enemyDestroyedClip;

    [Header("Playback")]
    [SerializeField, Min(1)] private int initialPoolSize = 8;
    [SerializeField] private bool allowPoolExpand = true;
    [SerializeField, Range(0f, 1f)] private float spatialBlend = 1f;
    [SerializeField, Min(0f)] private float minDistance = 1f;
    [SerializeField, Min(0f)] private float maxDistance = 15f;
    [SerializeField, Min(0.1f)] private float minPitch = 0.92f;
    [SerializeField, Min(0.1f)] private float maxPitch = 1.08f;

    private static GameAudio instance;
    private readonly List<AudioSource> sources = new();

    public static GameAudio Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameAudio>();
            }

            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        for (int i = 0; i < initialPoolSize; i++)
        {
            sources.Add(CreateSource());
        }
    }

    public void PlayPlayerShoot(Vector3 position) => PlayClip(playerShootClip, position);

    public void PlayTowerPlace(Vector3 position) => PlayClip(towerPlaceClip, position);

    public void PlayPlayerDamaged(Vector3 position) => PlayClip(playerDamagedClip, position);

    public void PlayPlayerDeath(Vector3 position) => PlayClip(playerDeathClip, position);

    public void PlayTowerShoot(Vector3 position) => PlayClip(towerShootClip, position);

    public void PlayEnemyDestroyed(Vector3 position) => PlayClip(enemyDestroyedClip, position);

    private void PlayClip(AudioClip clip, Vector3 position)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource source = GetAvailableSource();
        if (source == null)
        {
            return;
        }

        source.transform.position = position;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clip);
    }

    private AudioSource GetAvailableSource()
    {
        foreach (AudioSource source in sources)
        {
            if (!source.isPlaying)
            {
                return source;
            }
        }

        if (!allowPoolExpand)
        {
            return null;
        }

        AudioSource newSource = CreateSource();
        sources.Add(newSource);
        return newSource;
    }

    private AudioSource CreateSource()
    {
        GameObject sourceObject = new GameObject("AudioSource");
        sourceObject.transform.SetParent(transform, worldPositionStays: false);

        AudioSource source = sourceObject.AddComponent<AudioSource>();
        source.spatialBlend = spatialBlend;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.playOnAwake = false;
        return source;
    }
}
