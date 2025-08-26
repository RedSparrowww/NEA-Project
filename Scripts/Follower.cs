using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PathCreation;

public class Follower : MonoBehaviour
{
    public PathCreator pathCreator;
    public PathCreator BackPathCreator;
    public float speed = 0.1f;
    float distance;
    public float timer = 0f;
    [Header("Controller")]
    public bool isFront;
    public bool isBack;
    private bool isTurn = false;
    Vector3 startPosition;
    [Header("Path Turning")]
    public Transform[] Targets;
    public Transform[] BackTargets;
    private int indexTarget = 0;
    public float TurnSpeed = 30f;
    [Header("Confetti ")]
    public Transform ConfettiPos;
    public GameObject Confetti;
    public void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (isFront)
        {
            timer += Time.deltaTime;
            Sound_Manager.playsound("car_drive");
            
            distance += speed + Time.deltaTime;
            transform.position = pathCreator.path.GetPointAtDistance(distance);

            
            if (!isTurn && Vector3.Distance(transform.position, Targets[indexTarget].position) < 0.5f)
            {
                transform.Rotate(0, 90, 0);
                isTurn = true;
            }
            

            
            float distance2 = Vector3.Distance(transform.position, Targets[indexTarget].position);
            if (distance2 < 0.5f)
            {
                indexTarget++;
                isTurn = false;
            }

        }
        if (isBack)
        {
            timer += Time.deltaTime;
            Sound_Manager.playsound("car_drive");
            
            distance += speed + Time.deltaTime;
            transform.position = BackPathCreator.path.GetPointAtDistance(distance);

            
            if (indexTarget == 0 && !isTurn && Vector3.Distance(transform.position, BackTargets[indexTarget].position) < 0.5f)
            {
                transform.Rotate(0, -90, 0);
                isTurn = true;
            }
            
            if (indexTarget > 0 && !isTurn && Vector3.Distance(transform.position, BackTargets[indexTarget].position) < 0.5f)
            {
                transform.Rotate(0, 90, 0);
                isTurn = true;
            }

            float distance2 = Vector3.Distance(transform.position, BackTargets[indexTarget].position);
            if (distance2 < 0.5f)
            {
                indexTarget++;
                isTurn = false;
            }
        }
        ClickDetectr();
    }
    public void ClickDetectr()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("front"))
                {
                    isFront = true;
                }
            }
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("back"))
                {
                    isBack = true;
                }
            }
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "finish")
        {
            Sound_Manager.stopsound("car_drive");
            Instantiate(Confetti, ConfettiPos.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        if (other.gameObject.tag == "car" || other.gameObject.tag == "wall")
        {
            Sound_Manager.playsound("car_horn");
            if (timer < 0.5f)
            {
                isFront = false;
                isBack = false;

               
                transform.position = startPosition;
                distance = 0;

                
                Rigidbody otherRigidbody = other.gameObject.GetComponent<Rigidbody>();
                if (otherRigidbody != null)
                {
                    otherRigidbody.constraints = RigidbodyConstraints.FreezeAll;
                }
                timer = 0f;
            }
        }
    }
}
