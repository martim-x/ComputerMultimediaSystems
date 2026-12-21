using UnityEngine;
namespace Lab11
{
    public class BombImpact : MonoBehaviour
    {
        public AudioClip impact;
        public GameObject explosion;

        void OnCollisionEnter(Collision collision)
        {
            if (explosion)
            {
                var effect = Instantiate(explosion, transform.position, Quaternion.identity);
                var sound = effect.GetComponent<AudioSource>();
                sound.volume = .23f;
                sound.PlayOneShot(impact);
                Destroy(effect, 5);
            }
            else if (impact) AudioSource.PlayClipAtPoint(impact, transform.position);
            Destroy(gameObject);
        }
    }
}