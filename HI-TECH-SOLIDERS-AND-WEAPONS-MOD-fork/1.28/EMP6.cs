using UnityEngine;

namespace Mod
{
    public class EMP6 : MonoBehaviour
    {

        private GameObject Ruka;

        private GameObject RukaGlow;

        public void Awake()
        {
            Ruka = gameObject;



            BoxCollider2D bc;
            bc = gameObject.AddComponent<BoxCollider2D>() as BoxCollider2D;
            bc.size = new Vector2(10000f, 10000f);
            bc.isTrigger = true;
            bc.transform.parent = Ruka.transform;
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if(other.gameObject.GetComponent<Awake>() == null) 
            {
                  other.gameObject.GetComponent<AudioSource>().clip = ModAPI.LoadSound("tel.wav");
                other.gameObject.GetComponent<Rigidbody2D>().velocity = other.gameObject.GetComponent<Rigidbody2D>().velocity * 20;
                if(other.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude >= -5f & other.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude <= -3)
                {
                  other.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                }
            }



        }


        
    }
}
