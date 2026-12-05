class Component
{
    public GameObject Owner {get; internal set;} = null;

    public bool IsEnabled {get; set;} = true;

    public virtual void OnAttach() {}

    public virtual void Start() {}

    public virtual void Update(float deltaTime) {}
    public virtual void Render(IRenderer renderer) {}

    public virtual void OnDestroy() {}
}