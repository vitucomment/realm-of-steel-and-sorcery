using Realm.Shared;

namespace Realm.Core.FrameData
{
    /// <summary>Fichas de quadros montadas no boot, por <see cref="ActionId"/> denso. Nulo para ação sem ficha.</summary>
    public interface IActionSheetTable
    {
        /// <summary>Ficha da ação, ou nulo.</summary>
        ActionFrameSheet Get(ActionId action);
    }
}
