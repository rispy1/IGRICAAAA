using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Kretanje")]
    public float moveSpeed = 6f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 mousePos;

    [Header("Pucanje & Recoil")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 20f;
    
    public float recoilForce = 3f;      // Koliko jako metak gura igrača unazad
    public float spreadAngle = 3f;      // Mala nepreciznost (3-5 je idealno)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Ne radi ništa ako je igra pauzirana
        if (Time.timeScale == 0) return;

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0) return;

        // Pomeranje
        rb.MovePosition(rb.position + moveInput.normalized * moveSpeed * Time.fixedDeltaTime);

        // Rotacija prema mišu
        Vector2 lookDir = mousePos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }

    void Shoot()
    {
        // 1. RAČUNANJE NEPRECIZNOSTI (Spread)
        // Uzimamo trenutnu rotaciju i dodajemo mali nasumični minus ili plus ugao
        float randomSpread = Random.Range(-spreadAngle, spreadAngle);
        Quaternion bulletRotation = firePoint.rotation * Quaternion.Euler(0, 0, randomSpread);

        // 2. STVARANJE METKA
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        Rigidbody2D brb = bullet.GetComponent<Rigidbody2D>();
        
        if (brb != null)
        {
            brb.AddForce(bullet.transform.up * bulletForce, ForceMode2D.Impulse);
        }

        // 3. RECOIL (Trzaj unazad)
        // Guramo igrača u suprotnom smeru od onoga gde puca
        rb.AddForce(-firePoint.up * recoilForce, ForceMode2D.Impulse);
    }
}