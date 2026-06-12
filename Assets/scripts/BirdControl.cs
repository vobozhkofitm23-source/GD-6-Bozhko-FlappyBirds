using UnityEngine;
using DG.Tweening;

public class BirdControl : MonoBehaviour {

	public int rotateRate = 10;
	public float upSpeed = 10;
    public GameObject scoreMgr;

    public AudioClip jumpUp;
    public AudioClip hit;
    public AudioClip score;

    public bool inGame = false;

	private bool dead = false;
	private bool landed = false;

    private Sequence birdSequence;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.enabled = true;
        }
    }

    void Start () {
        float birdOffset = 0.05f;
        float birdTime = 0.3f;
        float birdStartY = transform.position.y;

        birdSequence = DOTween.Sequence();

        birdSequence.Append(transform.DOMoveY(birdStartY + birdOffset, birdTime).SetEase(Ease.Linear))
            .Append(transform.DOMoveY(birdStartY - 2 * birdOffset, 2 * birdTime).SetEase(Ease.Linear))
            .Append(transform.DOMoveY(birdStartY, birdTime).SetEase(Ease.Linear))
            .SetLoops(-1);
    }
	
	void Update () {
        if (!inGame)
        {
            return;
        }
        birdSequence.Kill();

		if (!dead)
		{
			if (Input.GetButtonDown("Fire1"))
			{
                JumpUp();
			}
		}

		if (!landed)
		{
			Rigidbody2D body = transform.GetComponent<Rigidbody2D>();
			ClampToCeiling(body);

			float v = body.linearVelocity.y;
			float rotate = Mathf.Min(Mathf.Max(-90, v * rotateRate + 60), 30);
			transform.rotation = Quaternion.Euler(0f, 0f, rotate);
		}
		else
		{
			transform.GetComponent<Rigidbody2D>().rotation = -90;
		}
	}

	void OnTriggerEnter2D (Collider2D other)
	{
		if (other.name == "land" || other.name == "pipe_up" || other.name == "pipe_down")
		{
            if (!dead)
            {
                dead = true;

                GameObject[] objs = GameObject.FindGameObjectsWithTag("movable");
                foreach (GameObject g in objs)
                {
                    g.BroadcastMessage("GameOver", SendMessageOptions.DontRequireReceiver);
                }

                if (animator != null)
                {
                    animator.SetTrigger("die");
                }

                AudioSource.PlayClipAtPoint(hit, Vector3.zero);

                GameOverUI.Show();
                GameMain.NotifyGameOver();
            }

			if (other.name == "land")
			{
				transform.GetComponent<Rigidbody2D>().gravityScale = 0;
				transform.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 0);

				landed = true;
			}
		}

        if (!dead && other.name == "pass_trigger")
        {
            scoreMgr.GetComponent<ScoreMgr>().AddScore();
            AudioSource.PlayClipAtPoint(score, Vector3.zero);
        }
	}

    public void JumpUp()
    {
        transform.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, upSpeed);
        AudioSource.PlayClipAtPoint(jumpUp, Vector3.zero);
    }
	
	public void GameOver()
	{
		dead = true;
	}

	private void ClampToCeiling(Rigidbody2D body)
	{
		float maxY = GameBounds.CalculateCeilingY();

		if (transform.position.y <= maxY)
		{
			return;
		}

		transform.position = new Vector3(transform.position.x, maxY, transform.position.z);

		if (body.linearVelocity.y > 0f)
		{
			body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
		}
	}
}
