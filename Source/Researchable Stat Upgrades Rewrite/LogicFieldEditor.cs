using System.Reflection;

namespace ResearchableStatUpgrades;

public class LogicFieldEditor(FieldInfo address, object valueFalse, object valueTrue, object instance)
{
    //kd8lvt here: Yay more reflection... >.>

    public void Resolve(bool b)
    {
        address.SetValue(instance, b ? valueTrue : valueFalse);
    }
}