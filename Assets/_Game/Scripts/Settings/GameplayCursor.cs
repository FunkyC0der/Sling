using UnityEngine;

namespace Sling.Settings
{
  public static class GameplayCursor
  {
    // A locked cursor is always hidden, so lock it only when it should not be shown.
    public static void Apply(bool isVisible)
    {
      Cursor.visible = isVisible;
      Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
    }
  }
}
