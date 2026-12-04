using UnityEngine;

public class Player_Controller : MonoBehaviour
{
    [SerializeField] private float jumpSpeed = 5f;

    public float Speed = 5;
    public float gravity = -9.81f;
    public float verticalspeed;
    private float horizontalMove;
    private float verticalMove;
    public float CoinsCollected;
    public Game_Manager game_Manager; 

    private CharacterController CharacterController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CharacterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxis("Horizontal");
        verticalMove = Input.GetAxis("Vertical");
        if (CharacterController.isGrounded == true)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                verticalspeed = jumpSpeed;
            }
        }
        verticalspeed += gravity * Time.deltaTime;

        Vector3 direction = new Vector3(horizontalMove, verticalspeed, verticalMove);
        CharacterController.Move(direction * Speed * Time.deltaTime);
    }
    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if(hit.gameObject.CompareTag("Collectable"))
        {
            Collectable_Controller collectable = hit.gameObject.GetComponent<Collectable_Controller>();
            if (!collectable.isCollected)
            {
                collectable.isCollected = true;
                game_Manager.CollectCoin();
                Destroy(hit.gameObject);
            }
        }
    }
}
