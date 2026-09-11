using UnityEngine;

public abstract class UpgradeID : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField, TextArea] private string description;

    [Header("Effect")]
    [SerializeField] private float value;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public float Value => value;
    public virtual bool IsPersistent => true;

    public virtual bool CanApply(UpgradeContext context)
    {
        return context != null;
    }

    public abstract void Apply(UpgradeContext context);

    protected virtual void OnValidate()
    {
        value = Mathf.Max(0f, value);
    }
}
