using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PathCreation;
public class Folllower4 : MonoBehaviour
{
    //The PathCreation Library allowed me to outline a path reference for movin forward and backwards
    public PathCreator pathCreator;
    public PathCreator BackPathCreator;

    //How fast the car is gunna move
    public float speed = 0.1f;
    float distance; //Needed variable to track the distance the car has travelled

    [Header("Controls")]
    public bool isFront; //Moving Forwards
    public bool isBack; //Moving backwards
    private bool isTurn = false; //Prevents multiple rotations at the same time
    Vector3 startPosition; //Stores initial position
    public float timer = 0f; //timer for movement

    [Header("Path turning")]
    public Transform[] Targets; // Waypoints for turning (F)
    public Transform[] BackTargets; // Waypoints for turning (B)
    private int indexTarget = 0; //Index of currrent waypoint
    public float TurnSpeed = 30f; //Rotation speed

    [Header("Confetti ")]
    public Transform ConfettiPos; // Where the confetti should appeear
    public GameObject Confetti;

    public void Start()
    {
        //Store the starting position for resets
        startPosition = transform.position;
    }

    void Update()
    {
        if (isFront) //Move forward
        {
            timer += Time.deltaTime;
            Sound_Manager.playsound("car_drive");
            // car will move forward along assigned path
            distance += speed + Time.deltaTime;
            transform.position = pathCreator.path.GetPointAtDistance(distance);

            // Rotate when waypoint reached
            if (!isTurn && Vector3.Distance(transform.position, Targets[indexTarget].position) < 0.5f)
            {
                transform.Rotate(0, 90, 0);
                isTurn = true;
            }

            // Move to next waypoint
            float distance2 = Vector3.Distance(transform.position, Targets[indexTarget].position);
            if (distance2 < 0.5f)
            {
                indexTarget++;
                isTurn = false;
            }
        }
        if (isBack) //Move backwards
        {
            timer += Time.deltaTime;
            Sound_Manager.playsound("car_drive");
            // Car moves along backwards path
            distance += speed + Time.deltaTime;
            transform.position = BackPathCreator.path.GetPointAtDistance(distance);

            // Rotate at waypoints but for backwards movement
            if (indexTarget == 0 && !isTurn && Vector3.Distance(transform.position, BackTargets[indexTarget].position) < 0.5f)
            {
                transform.Rotate(0, -90, 0); // Only for first waypoint
                isTurn = true;
            }
            
            if (indexTarget > 0 && !isTurn && Vector3.Distance(transform.position, BackTargets[indexTarget].position) < 0.5f)
            {
                transform.Rotate(0, 90, 0); //Rest of waypoints
                isTurn = true;
            }

            float distance2 = Vector3.Distance(transform.position, BackTargets[indexTarget].position);
            if (distance2 < 0.5f)
            {
                indexTarget++;
                isTurn = false;
            }
        }
        ClickDetectr(); //Check for clicks in order for movement to occur
    }
    public void ClickDetectr()
    {
        if (Input.GetMouseButtonDown(0)) //Left click
        {

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("front4"))
                {
                    isFront = true;
                }
            }
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("back4"))
                {
                    isBack = true;
                }
            }
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "finish") //if car reaches finish line
        {
            Sound_Manager.stopsound("car_drive"); //SStop car sound
            Instantiate(Confetti, ConfettiPos.transform.position, Quaternion.identity); //Confetti spawn
            Destroy(gameObject);
        }
        if (other.gameObject.tag == "car" || other.gameObject.tag == "wall") //If collides with obsticle
        {
            Sound_Manager.playsound("car_horn");
            if (timer < 0.5f)//For collision that happens quickly after movement error
            {
                isFront = false;
                isBack = false;

                //Reset position
                transform.position = startPosition;
                distance = 0;

                //Freeze collided object
                Rigidbody otherRigidbody = other.gameObject.GetComponent<Rigidbody>();
                if (otherRigidbody != null)
                {
                    otherRigidbody.constraints = RigidbodyConstraints.FreezeAll;
                }
            }
            timer = 0f;
        }
    }
}
