using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
	public KeyCode up = KeyCode.UpArrow;

	public KeyCode down = KeyCode.DownArrow;

	public KeyCode left = KeyCode.LeftArrow;

	public KeyCode right = KeyCode.RightArrow;

	private KeyCode mostRecentDirection;

	public bool goingLeft;

	public bool goingRight;

	public bool goingUp;

	public bool goingDown;

	public bool facingRight;

	private float jumpForce = 10f;

	private float velocity = 5f;

	private Animator animator;

	public bool jumping;

	public static bool gameStart = true;

	public string resName;

	private float coolDownTime = 3f;

	private float damagedElapsed;

	private int coins;

	private bool invulnerable;

	private bool isShopOpen;

	private float health;

	private float maxHealth = 100f;

	public Text coinMsg;

	public Image healthBar;

	public Sprite jumpSprite;

	public Sprite fallingSprite;

	public Sprite returnSprite;

	public AudioClip hurtSound;

	public int Coins
	{
		get
		{
			return coins;
		}
		set
		{
			coins = value;
			coinMsg.text = "Coins: " + coins;
		}
	}

	public bool IsShopOpen
	{
		get
		{
			return isShopOpen;
		}
		set
		{
			isShopOpen = value;
		}
	}

	public float MaxHealth
	{
		get
		{
			return maxHealth;
		}
		set
		{
			maxHealth = value;
		}
	}

	private void Start()
	{
		PlayerInfo.Restore(this);
		health = maxHealth;
		animator = GetComponent<Animator>();
		animator.enabled = false;
		animator.speed = 0.8f * velocity;
		damagedElapsed = coolDownTime;
	}

	private void Update()
	{
		if (isShopOpen)
		{
			return;
		}
		if (damagedElapsed < coolDownTime)
		{
			damagedElapsed += Time.deltaTime;
		}
		else
		{
			GetComponent<SpriteRenderer>().color = Color.white;
		}
		Vector3 position = base.transform.position;
		if (gameStart)
		{
			if (Input.GetKeyDown(left))
			{
				mostRecentDirection = left;
				setSpriteDir(right: false);
				facingRight = false;
				goingLeft = true;
			}
			else if (Input.GetKeyUp(left))
			{
				goingLeft = false;
			}
			else if (Input.GetKeyDown(right))
			{
				mostRecentDirection = right;
				setSpriteDir(right: true);
				facingRight = true;
				goingRight = true;
			}
			else if (Input.GetKeyUp(right))
			{
				goingRight = false;
			}
			if (Input.GetKeyDown(up) && !jumping)
			{
				jumping = true;
				GetComponent<SpriteRenderer>().sprite = jumpSprite;
				GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
				position.y += 1f;
			}
			if (mostRecentDirection == left && goingLeft)
			{
				animator.enabled = !jumping;
				float num = velocity * Time.deltaTime;
				position.x -= num;
			}
			else if (mostRecentDirection == right && goingRight)
			{
				animator.enabled = !jumping;
				float num2 = velocity * Time.deltaTime;
				position.x += num2;
			}
			else
			{
				animator.enabled = false;
			}
			if (base.gameObject.GetComponent<Rigidbody2D>().velocity.y < -1f)
			{
				base.gameObject.GetComponent<SpriteRenderer>().sprite = fallingSprite;
			}
			base.transform.position = position;
		}
	}

	public bool isFacingRight()
	{
		return facingRight;
	}

	public void setSpriteDir(bool right)
	{
		Vector3 localScale = base.transform.localScale;
		if (!right && localScale.x > 0f)
		{
			localScale.x *= -1f;
		}
		else if (right && localScale.x < 0f)
		{
			localScale.x *= -1f;
		}
		base.transform.localScale = localScale;
	}

	public void setJumping(bool status)
	{
		jumping = status;
	}

	public void setJumpForce(float force)
	{
		jumpForce = force;
	}

	public float getJumpForce()
	{
		return jumpForce;
	}

	public void setSpeed(float s)
	{
		velocity = s;
	}

	public float getSpeed()
	{
		return velocity;
	}

	public void setHealth(float h)
	{
		health = h;
		scaleHealthBar();
	}

	public float getHealth()
	{
		return health;
	}

	public void setInvulnerable(bool invul)
	{
		invulnerable = invul;
	}

	public void OnCollisionEnter2D(Collision2D collide)
	{
		hazardCollision(collide);
	}

	public void OnCollisionStay2D(Collision2D collide)
	{
		hazardCollision(collide);
	}

	public void hazardCollision(Collision2D collide)
	{
		if (collide.gameObject.tag == "hazard")
		{
			Debug.Log("Hit Hazard");
			if (damagedElapsed >= coolDownTime && !invulnerable)
			{
				takeDamage();
			}
		}
	}

	public void OnTriggerEnter2D(Collider2D collide)
	{
		land(collide);
	}

	public void OnTriggerStay2D(Collider2D collide)
	{
		land(collide);
	}

	public void land(Collider2D collide)
	{
		if (!(collide.gameObject.GetComponent<PowerUp>() != null))
		{
			jumping = false;
			GetComponent<SpriteRenderer>().sprite = returnSprite;
		}
	}

	public void takeDamage()
	{
		Debug.Log("Taking Damage");
		AudioSource.PlayClipAtPoint(hurtSound, default(Vector3));
		GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.3f);
		health -= 10f;
		health = Mathf.Max(health, 0f);
		scaleHealthBar();
		if (health == 0f)
		{
			isShopOpen = true;
		}
		damagedElapsed = 0f;
	}

	private void scaleHealthBar()
	{
		Vector3 localScale = healthBar.transform.localScale;
		localScale.x = health / maxHealth;
		healthBar.transform.localScale = localScale;
	}

	public void gainCoin()
	{
		coins++;
		coinMsg.text = "Coins: " + coins;
	}
}
