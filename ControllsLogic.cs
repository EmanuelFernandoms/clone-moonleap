using UnityEngine;
using System.Collections;

public class ContolsLogic : MonoBehaviour
{
    EntityStats entity;
    public float velocidade;
    public float velocidadeBase;
    private Rigidbody2D rb2d;
    public float jumpForce;
    bool grounded;
    bool lastGroundedState;
    private bool isNormalWorld = true; // true = mundo normal, false = mundo invertido
    private GameObject[] enemies;
    private GameObject[] espinhos; // espinhos normais (mundo normal)
    private GameObject[] espinhosInvertidos; // espinhos invertidos (mundo invertido)
    private GameObject lightSky; // background do mundo normal
    private GameObject nightSky; // background do mundo invertido
    public float worldSwitchDelay = 5f; // Delay em segundos antes de trocar de mundo

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entity = gameObject.GetComponent<EntityStats>();
        rb2d = gameObject.GetComponent<Rigidbody2D>();
        
        // Garante que o player não trave nas paredes (atrito zero)
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            PhysicsMaterial2D material = new PhysicsMaterial2D("PlayerMaterial");
            material.friction = 0f;
            collider.sharedMaterial = material;
        }
        
        // Inicializa os mundos no estado correto (mundo normal)
        InitializeWorlds();
        
        // Debug para verificar o delay configurado
        Debug.Log("World Switch Delay inicializado com: " + worldSwitchDelay + " segundos");
    }

    // Update is called once per frame
    void Update()
    {
        Jump();
    }
    
    void FixedUpdate()
    {
        Movimento();
    }
    
    public void SetGrounded(bool value)
    {
        grounded = value;   
    }
    
    public bool IsWalking()
    {
        // Retorna true se o player estiver se movendo horizontalmente
        float horizontal = Input.GetAxis("Horizontal");
        return Mathf.Abs(horizontal) > 0.1f;
    }
    
    public float GetHorizontalInput()
    {
        // Retorna o valor do input horizontal (-1 a 1)
        return Input.GetAxis("Horizontal");
    }

    public void Movimento()
    {
        // movimento horizontal
        float horizontal = Input.GetAxis("Horizontal");
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        // movimento horizontal sem afetar o Y
        rb.linearVelocity = new Vector2(horizontal * entity.velocidade, rb.linearVelocity.y);


    }

    void Jump()
    {
        if((Input.GetKeyDown(KeyCode.Space) 
        || Input.GetKeyDown(KeyCode.UpArrow))
        && grounded)
        {
            rb2d.linearVelocity = Vector2.up * jumpForce;
            StartCoroutine(SwitchWorldDelayed());
        }
    }
    
    void InitializeWorlds()
    {
        // Garante que inicia no mundo normal
        isNormalWorld = true;
        
        // Armazena referências aos objetos (busca antes de desativar qualquer um)
        enemies = GameObject.FindGameObjectsWithTag("enemy");
        espinhos = GameObject.FindGameObjectsWithTag("espinho");
        espinhosInvertidos = GameObject.FindGameObjectsWithTag("espinho_invertido");
        
        // Busca os backgrounds pelo nome
        lightSky = GameObject.Find("light_sky");
        nightSky = GameObject.Find("night_sky");
        
        // Ativa inimigos (mundo normal)
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
                enemy.SetActive(true);
        }
        
        // Ativa espinhos normais (mundo normal)
        foreach (GameObject espinho in espinhos)
        {
            if (espinho != null)
                espinho.SetActive(true);
        }
        
        // Desativa espinhos invertidos (mundo invertido)
        foreach (GameObject espinho in espinhosInvertidos)
        {
            if (espinho != null)
                espinho.SetActive(false);
        }
        
        // Ativa light_sky e desativa night_sky (mundo normal)
        if (lightSky != null)
            lightSky.SetActive(true);
        if (nightSky != null)
            nightSky.SetActive(false);
    }
    
    IEnumerator SwitchWorldDelayed()
    {
        // Debug para verificar o delay sendo usado
        Debug.Log("Delay configurado: " + worldSwitchDelay + " segundos");
        
        // Espera o delay antes de trocar de mundo
        yield return new WaitForSeconds(worldSwitchDelay);
        
        // Agora troca de mundo
        SwitchWorld();
    }
    
    void SwitchWorld()
    {
        // Alterna entre mundo normal e invertido
        isNormalWorld = !isNormalWorld;
        
        Debug.Log("Trocando mundo! Mundo normal: " + isNormalWorld);
        
        // Ativa/desativa inimigos (mundo normal) usando as referências armazenadas
        if (enemies != null)
        {
            Debug.Log("Encontrou " + enemies.Length + " inimigos");
            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                {
                    enemy.SetActive(isNormalWorld);
                    Debug.Log("Inimigo " + enemy.name + " ativo: " + isNormalWorld);
                }
            }
        }
        else
        {
            Debug.LogWarning("Array de inimigos é null!");
        }
        
        // Ativa/desativa espinhos normais (mundo normal) usando as referências armazenadas
        if (espinhos != null)
        {
            Debug.Log("Encontrou " + espinhos.Length + " espinhos normais");
            foreach (GameObject espinho in espinhos)
            {
                if (espinho != null)
                {
                    espinho.SetActive(isNormalWorld);
                    Debug.Log("Espinho " + espinho.name + " ativo: " + isNormalWorld);
                }
            }
        }
        else
        {
            Debug.LogWarning("Array de espinhos normais é null!");
        }
        
        // Ativa/desativa espinhos invertidos (mundo invertido) usando as referências armazenadas
        if (espinhosInvertidos != null)
        {
            Debug.Log("Encontrou " + espinhosInvertidos.Length + " espinhos invertidos");
            foreach (GameObject espinho in espinhosInvertidos)
            {
                if (espinho != null)
                {
                    espinho.SetActive(!isNormalWorld);
                    Debug.Log("Espinho invertido " + espinho.name + " ativo: " + !isNormalWorld);
                }
            }
        }
        else
        {
            Debug.LogWarning("Array de espinhos invertidos é null!");
        }
        
        // Ativa/desativa backgrounds
        if (lightSky != null)
        {
            lightSky.SetActive(isNormalWorld);
        }
        if (nightSky != null)
        {
            nightSky.SetActive(!isNormalWorld);
        }
    }
}
