using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance {get;private set;}
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int enemiesPerWave=10;
    [SerializeField] private float timeBetweenEnemies=.25f,timeBetweenWaves=2f;
    [SerializeField] private bool showDebugHud=true;
    private int aliveEnemies,score,waveNumber,charge,kills,completedWaves,chargePerKill=10;
    private EnemyHealth boss;
    private bool ultimateActive,paused,upgrading,finished,victory,intermission;
    private PlayerHealth player;
    private PlayerController controller;
    private float runStart,elapsed,announcementUntil;
    private string announcement="";
    private int[] choices=new int[3];
    private static readonly string[] UpgradeNames={"AMBER FURY","VITALITY","SWIFT STEPS","QUICK HANDS","HIVE BLESSING","PHANTOM STEP"};
    private static readonly string[] UpgradeNotes={"+1 damage per hit","+20 maximum and current HP","+12% movement speed","15% shorter attack cooldown","+3 ultimate charge per kill","20% shorter dash cooldown"};
    public int Score=>score;
    public int WaveNumber=>waveNumber;
    public int AliveEnemies=>aliveEnemies;
    public bool CanPlay=>player!=null&&!player.IsDead&&!finished&&!paused&&!upgrading&&Time.timeScale>0;
    private bool RunAlive=>player!=null&&!player.IsDead&&!finished;
    private void Awake(){if(Instance!=null&&Instance!=this){Destroy(gameObject);return;}Instance=this;}
    private void OnDestroy(){if(Instance==this)Instance=null;}
    private void Start()
    {
        Time.timeScale=1;player=FindFirstObjectByType<PlayerHealth>();if(player!=null)controller=player.GetComponent<PlayerController>();
        runStart=Time.time;HiveAudio.StartMusic(gameObject);HiveArena.FitCamera();
        GameObject bg=GameObject.Find("Background");Sprite map=HiveClass.SpriteFor(HiveClass.MapArt[HiveClass.Map]);
        if(bg!=null&&map!=null){bg.GetComponent<SpriteRenderer>().sprite=map;bg.transform.localScale=new Vector3(17.78f/map.bounds.size.x,10f/map.bounds.size.y,1);}
        HiveArena.Build(HiveClass.Map);
        if(enemyPrefab==null||player==null){Debug.LogError("MainGame is missing its player or enemy prefab.");return;}
        StartCoroutine(SpawnWaves());
    }
    private IEnumerator SpawnWaves()
    {
        intermission=true;yield return new WaitForSeconds(1.5f);
        while(RunAlive)
        {
            intermission=false;waveNumber++;boss=null;
            if(!HiveClass.Endless)
            {
                announcement=waveNumber==1?"The fallen crown has awakened.":waveNumber==3?"The Queen guards the corrupted swarm.":waveNumber==6?"The Sentinel stands in your way.":waveNumber==10?"The King rises. End his curse.":"";
                announcementUntil=Time.time+3.4f;
            }
            int bossKind=waveNumber==3?1:waveNumber==6?2:waveNumber==10?3:HiveClass.Endless&&waveNumber>10&&waveNumber%3==0?1+(waveNumber/3-1)%3:0;
            if(bossKind>0)
            {boss=Spawn(bossKind);}
            else
            {
                int count=Mathf.Clamp(enemiesPerWave-4+waveNumber*2,8,36);
                for(int i=0;i<count&&RunAlive;i++)
                {
                    int type=0;
                    if(waveNumber>=2&&i%4==1)type=4;
                    if(waveNumber>=4&&i%5==2)type=5;
                    if(waveNumber>=5&&i%6==3)type=6;
                    Spawn(type);yield return new WaitForSeconds(Mathf.Max(.12f,timeBetweenEnemies));
                }
            }
            yield return new WaitUntil(()=>!RunAlive||aliveEnemies==0&&!ultimateActive);
            if(!RunAlive)yield break;
            completedWaves=waveNumber;HiveClass.SaveRecord(score);
            foreach(HostileBolt bolt in FindObjectsByType<HostileBolt>(FindObjectsSortMode.None))Destroy(bolt.gameObject);
            if(!HiveClass.Endless&&waveNumber==10){Finish(true);yield break;}
            if(waveNumber%2==0)
            {
                ChooseUpgrades();yield return new WaitUntil(()=>!upgrading||!RunAlive);if(!RunAlive)yield break;
            }
            intermission=true;yield return new WaitForSeconds(timeBetweenWaves);
        }
    }
    private EnemyHealth Spawn(int kind)
    {
        GameObject unit=Instantiate(enemyPrefab,GetSpawnPoint(),Quaternion.identity);EnemyHealth health=unit.GetComponent<EnemyHealth>();
        health.Configure(kind,waveNumber);unit.GetComponent<EnemyMovement>().Configure(kind,waveNumber);aliveEnemies++;return health;
    }
    private Vector3 GetSpawnPoint()
    {
        Vector2 best=new Vector2(7.3f,3.7f);float bestDistance=-1;
        for(int attempt=0;attempt<14;attempt++)
        {
            int edge=Random.Range(0,4);float x=Random.Range(-7.3f,7.3f),y=Random.Range(-3.7f,3.7f);
            if(edge==0)x=-7.3f;if(edge==1)x=7.3f;if(edge==2)y=-3.7f;if(edge==3)y=3.7f;
            Vector2 p=new Vector2(x,y);if(HiveArena.Blocked(p,.75f))continue;
            float d=Vector2.Distance(p,player.transform.position);if(d>bestDistance){best=p;bestDistance=d;}if(d>=3.3f)return p;
        }
        return best;
    }
    public void EnemyKilled(int points)
    {if(finished)return;aliveEnemies=Mathf.Max(0,aliveEnemies-1);score+=points;kills++;if(!ultimateActive)charge=Mathf.Min(100,charge+chargePerKill);}
    public void Finish(bool won)
    {if(finished)return;finished=true;victory=won;paused=false;upgrading=false;elapsed=Time.time-runStart;HiveClass.SaveRecord(score);Time.timeScale=0;HiveAudio.Play(won?"victory":"hurt",.5f);}
    private void ChooseUpgrades()
    {
        for(int i=0;i<choices.Length;i++)
        {int candidate;bool duplicate;do{candidate=Random.Range(0,UpgradeNames.Length);duplicate=false;for(int j=0;j<i;j++)if(choices[j]==candidate)duplicate=true;}while(duplicate);choices[i]=candidate;}
        upgrading=true;Time.timeScale=0;
    }
    private void SelectUpgrade(int index)
    {if(!upgrading)return;int kind=choices[index];if(kind==4)chargePerKill=Mathf.Min(25,chargePerKill+3);else controller.Upgrade(kind);upgrading=false;Time.timeScale=1;HiveAudio.Play("heal",.45f);}
    private void Menu(){HiveClass.SaveRecord(score);Time.timeScale=1;SceneManager.LoadScene("Loading");}
    private void Restart(){HiveClass.SaveRecord(score);HiveLoading.Restart();}
    private void Update()
    {
        HiveArena.FitCamera();
        if(finished){if(Input.GetKeyDown(KeyCode.R))Restart();else if(Input.GetKeyDown(KeyCode.Escape))Menu();return;}
        if(upgrading){if(Input.GetKeyDown(KeyCode.Alpha1))SelectUpgrade(0);else if(Input.GetKeyDown(KeyCode.Alpha2))SelectUpgrade(1);else if(Input.GetKeyDown(KeyCode.Alpha3))SelectUpgrade(2);return;}
        if(Input.GetKeyDown(KeyCode.Escape)&&RunAlive){paused=!paused;Time.timeScale=paused?0:1;return;}
        if(!CanPlay||ultimateActive||charge<100||aliveEnemies==0||!Input.GetKeyDown(KeyCode.Q))return;
        Vector3 center=player.transform.position;int selected=HiveClass.Selected;
        if(selected==2&&Nearest(center,5,true)==null)return;
        charge=0;ultimateActive=true;HiveAudio.Play("ultimate",.65f);
        if(selected==0){player.Protect(3f);StrikeArea(center,4.5f,12,HiveClass.Colors[0]);ultimateActive=false;}
        else if(selected==1)StartCoroutine(Meteors());else StartCoroutine(PhantomStrikes());
    }
    private void StrikeArea(Vector3 center,float radius,int damage,Color color)
    {
        HiveEffects.Burst(center,color,55,5f,.5f);HiveEffects.Ring(center,radius,color);
        foreach(EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            if(!enemy.IsDead&&Vector2.Distance(center,enemy.transform.position)<=radius&&!HiveArena.SegmentBlocked(center,enemy.transform.position))enemy.TakeDamage(damage);
    }
    private EnemyHealth Nearest(Vector3 center,float range,bool lineOfSight)
    {
        EnemyHealth target=null;float best=range*range;
        foreach(EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {if(enemy.IsDead||lineOfSight&&HiveArena.SegmentBlocked(center,enemy.transform.position))continue;float d=(enemy.transform.position-center).sqrMagnitude;if(d<best){best=d;target=enemy;}}
        return target;
    }
    private IEnumerator Meteors()
    {
        for(int i=0;i<5&&RunAlive;i++)
        {
            EnemyHealth target=Nearest(player.transform.position,20,false);if(target==null)break;Vector3 center=target.transform.position;
            HiveEffects.Ring(center,1.65f,HiveClass.Colors[1]);yield return StartCoroutine(HiveEffects.FallingMeteor(center,HiveClass.Colors[1]));
            if(!RunAlive)break;StrikeArea(center,1.65f,6,HiveClass.Colors[1]);HiveAudio.Play("explosion",.3f);yield return new WaitForSeconds(.15f);
        }
        ultimateActive=false;
    }
    private IEnumerator PhantomStrikes()
    {
        player.Evade(2f);
        for(int i=0;i<5&&RunAlive;i++)
        {
            EnemyHealth target=Nearest(player.transform.position,5,true);if(target==null)break;Vector3 center=target.transform.position;
            HiveEffects.Slash(player.transform.position,center,HiveClass.Colors[2]);target.TakeDamage(5);HiveEffects.Burst(center,HiveClass.Colors[2],18,3f,.25f);HiveAudio.Play("hit",.35f);yield return new WaitForSeconds(.25f);
        }
        ultimateActive=false;
    }
    private void OnApplicationQuit(){HiveClass.SaveRecord(score);}
    private void OnGUI()
    {
        if(player==null||!showDebugHud)return;Matrix4x4 old=HiveUI.Begin();
        HiveUI.Panel(new Rect(12,10,320,77));HiveUI.Label(new Rect(26,13,300,30),$"WAVE {waveNumber}{(HiveClass.Endless?"":" / 10")}   |   SCORE {score}",20);
        HiveUI.Label(new Rect(26,43,300,23),HiveClass.Maps[HiveClass.Map],14);HiveUI.Label(new Rect(26,64,300,18),HiveClass.Endless?"ENDLESS MODE":"STORY MODE",12);
        HiveUI.Panel(new Rect(948,10,320,77));HiveUI.Label(new Rect(962,13,292,30),$"HP  {player.CurrentHealth} / {player.MaxHealth}",20,true);HiveUI.Bar(new Rect(962,44,292,15),(float)player.CurrentHealth/player.MaxHealth,new Color(.72f,.25f,.19f));
        HiveUI.Label(new Rect(962,61,292,20),player.IsProtected?"PROTECTED":"BEST  "+Mathf.Max(HiveClass.Record,score),12,true);
        HiveUI.Panel(new Rect(12,628,390,80));HiveUI.Label(new Rect(26,632,360,22),HiveClass.Names[HiveClass.Selected],16);HiveUI.Bar(new Rect(26,659,360,13),charge/100f,new Color(.90f,.64f,.19f));
        HiveUI.Label(new Rect(26,675,360,24),ultimateActive?"ULTIMATE ACTIVE":charge==100?"Q  •  "+HiveClass.Ultimates[HiveClass.Selected]+" READY":$"Q  •  ULTIMATE {charge}%",14);
        HiveUI.Panel(new Rect(1010,642,258,66));HiveUI.Label(new Rect(1023,648,232,24),"SHIFT  •  DASH",15,true);HiveUI.Bar(new Rect(1024,680,230,11),controller!=null?controller.DashFraction:0,new Color(.39f,.74f,.85f));
        if(boss!=null&&!boss.IsDead){HiveUI.Panel(new Rect(374,10,532,70));HiveUI.Label(new Rect(390,14,500,30),boss.BossName,21,true);HiveUI.Bar(new Rect(390,48,500,15),boss.HealthFraction,new Color(.68f,.24f,.44f));}
        else if(intermission&&!paused&&!upgrading&&!finished)HiveUI.Label(new Rect(380,90,520,34),waveNumber==0?"PREPARE YOURSELF":"NEXT WAVE APPROACHING",20,true);
        if(!paused&&!upgrading&&!finished&&Time.time<announcementUntil&&!string.IsNullOrEmpty(announcement))
        {HiveUI.Panel(new Rect(330,102,620,42));HiveUI.Label(new Rect(342,105,596,36),announcement,19,true);}
        if(paused)
        {
            HiveUI.Overlay();HiveUI.Panel(new Rect(420,165,440,390));HiveUI.Label(new Rect(420,184,440,60),"PAUSED",42,true);
            if(HiveUI.Button(new Rect(480,270,320,48),"RESUME")){paused=false;Time.timeScale=1;}
            HiveUI.Volume(new Rect(480,340,320,58));
            if(HiveUI.Button(new Rect(480,418,320,42),"RESTART"))Restart();
            if(HiveUI.Button(new Rect(480,475,320,42),"MAIN MENU"))Menu();
        }
        else if(upgrading)
        {
            HiveUI.Overlay();HiveUI.Label(new Rect(0,125,1280,60),"CHOOSE YOUR UPGRADE",38,true);HiveUI.Label(new Rect(0,192,1280,35),$"WAVE {waveNumber} CLEARED  •  SELECT ONE BLESSING",18,true);
            for(int i=0;i<3;i++){float x=172+i*314;HiveUI.Panel(new Rect(x,275,308,220));HiveUI.Label(new Rect(x+8,302,292,40),UpgradeNames[choices[i]],23,true);HiveUI.Label(new Rect(x+8,355,292,38),UpgradeNotes[choices[i]],16,true);if(HiveUI.Button(new Rect(x+33,425,242,42),$"SELECT  [{i+1}]"))SelectUpgrade(i);}
        }
        else if(finished)
        {
            HiveUI.Overlay();HiveUI.Panel(new Rect(350,110,580,510));HiveUI.Label(new Rect(350,135,580,75),victory?"VICTORY":"GAME OVER",52,true);
            HiveUI.Label(new Rect(370,210,540,36),victory?"The Fallen King has fallen.":"The Hive awaits another guardian.",19,true);
            HiveUI.Label(new Rect(370,262,540,32),$"SCORE   {score}     |     BEST   {HiveClass.Record}",22,true);
            HiveUI.Label(new Rect(370,300,540,32),$"WAVES CLEARED   {completedWaves}   |   KILLS   {kills}",20,true);
            HiveUI.Label(new Rect(370,340,540,32),$"TIME   {Mathf.FloorToInt(elapsed/60):00}:{Mathf.FloorToInt(elapsed%60):00}",19,true);
            if(HiveUI.Button(new Rect(480,420,320,50),"PLAY AGAIN  [R]"))Restart();
            if(HiveUI.Button(new Rect(480,488,320,50),"MAIN MENU  [ESC]"))Menu();
        }
        HiveUI.End(old);
    }
}
