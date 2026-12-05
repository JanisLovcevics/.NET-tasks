class GameObject
{
    public string Name {get; set;}
    public bool isActive {get; set;} = true;
    public bool IsDestroyed {get; private set;}
    public Scene? Scene {get; internal set;}

    private readonly List<Component> _components = new ();
    private readonly List<Component> _pendingStart = new ();

    public GameObject(string name = "GameObject")
    {
        Name = name;
    }

    public T AddComponent<T>() where T : Component, new()
    {
        var component = new T {Owner = this};
        _components.Add(component);
        _pendingStart.Add(component);
        component.OnAttach();
        return component;
    }

    public T? GetComponent<T>() where T : class
    {
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i] is T match)
            {
                return match;
            }
        }
        return null;
    }

    public bool RemoveComponent<T>() where T : Component
    {
        var component = GetComponent<T>();
        if(component == null) return false;

        component.OnDestroy();
        _components.Remove(component);
        _pendingStart.Remove(component);
        return true;
    }

    public void Update(float deltaTime)
    {
        if(!isActive || IsDestroyed) return;

        if (_pendingStart.Count > 0)
        {
            for (int i = 0; i < _pendingStart.Count; i++)
                _pendingStart[i].Start();
            _pendingStart.Clear();
        }

        for (int i = 0; i < _components.Count; i++)
        {
            if(_components[i].IsEnabled)
                _components[i].Update(deltaTime);
        }
    }

    public void Render(IRenderer renderer)
    {
        if (!isActive || IsDestroyed) return;

        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i].IsEnabled)
                _components[i].Render(renderer);
        }
    }

    public void Destroy()
    {
        if (IsDestroyed) return;
        IsDestroyed = true;

        for (int i = _components.Count - 1; i >= 0; i--)
            _components[i].OnDestroy();
        
        _components.Clear();
        _pendingStart.Clear();
    }
}