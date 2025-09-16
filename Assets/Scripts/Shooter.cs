using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject[]  candyPrefabs;
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    public float baseWidth;

    void Update()
    {
        if (Input.GetButtonDown("Fire1")) Shot();
        
    }

    GameObject SampleCandy()
    {
        int index = Random.Range(0, candyPrefabs.Length);
        return candyPrefabs[index];
    }

    Vector3 GetInstantiatePosition()
    {
        float x = baseWidth * (Input.mousePosition.x / Screen.width)
        - (baseWidth / 2);
        return transform.position + new Vector3(x, 0, 0);
    }
    public void Shot()
    {
        if (candyManager.GetCandyAmount() <= 0)
        {
            return;
        }
        GameObject candy = Instantiate(
            //何を
            SampleCandy(),
            //どこに
            GetInstantiatePosition(),
            //どの向きで(0,0,0)
            //Quaternion.Euler(0, 0, 45)
            Quaternion.identity
        );
        //一時停止
        //Debug.Break();

        //candy.transform.parent = candyParentTransform;
        candy.transform.SetParent(candyParentTransform, true);

        Rigidbody candyRigidBody = candy.GetComponent<Rigidbody>();
        candyRigidBody.AddForce(transform.forward * shotForce);
        candyRigidBody.AddTorque(new Vector3(0, shotTorque, 0));

        candyManager.ConsumeCandy();

    }
}
