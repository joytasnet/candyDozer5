using System.Collections;
using UnityEngine;
using TMPro;

public class Shooter : MonoBehaviour
{
    const int MaxShotPower = 5;
    const int RecoverSeconds = 3;

    int shotPower = MaxShotPower;
    AudioSource shotSound;
    public GameObject[] candyPrefabs;
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    public float baseWidth;

    public TextMeshProUGUI powerText;
    void Start()
    {
        shotSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1")) Shot();
        DrawPower();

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
        if (shotPower <= 0)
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
        ConsumePower();
        shotSound.Play();

    }
    void DrawPower()
    {
        string label = "";
        for (int i = 0; i < shotPower; i++)
        {
            label = label + "+";
        }
        powerText.text = label;
    }
    void ConsumePower()
    {
        shotPower--;
        StartCoroutine(RecoverPower());
    }

    IEnumerator RecoverPower()
    {
        yield return new WaitForSeconds(RecoverSeconds);
        shotPower++;
    }

}
