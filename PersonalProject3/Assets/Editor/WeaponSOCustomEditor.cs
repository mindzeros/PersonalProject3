using UnityEditor;

namespace Combat.Weapon
{
    [CustomEditor(typeof(WeaponSO))]
    public class WeaponSOCustomEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var attackType = serializedObject.FindProperty("attackType");
            AttackType weaponAttackType = (AttackType)attackType.enumValueIndex;

            EditorGUILayout.PropertyField(serializedObject.FindProperty("weaponName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("weaponSprite"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shootType"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("attackType"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("firePos"));

            if (weaponAttackType != AttackType.None)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("damage"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("swapDelay"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("attackDelay"));
            }

            if (weaponAttackType == AttackType.Hitscan)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("ammo"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("reserveAmmo"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("maxAmmo"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("attackLength"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("reloadDelay"));
            }
            else if (weaponAttackType == AttackType.Sword)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("attackLength"));
            }
            else if (weaponAttackType == AttackType.Projectile)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("ammo"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("reserveAmmo"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("maxAmmo"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("reloadDelay"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("velocity"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("bulletPrefab"));
            }

           serializedObject.ApplyModifiedProperties();
        }
    }
}
