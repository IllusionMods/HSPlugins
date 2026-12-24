using UnityEngine;
#if AISHOUJO || HONEYSELECT2
using AIChara;
#endif
using ToolBox.Extensions;

namespace HSPE.AMModules
{
    // The game recreates accessories, clothes, hair and the head when the character is replaced.
    // Remember where a bone was and which item it belonged to, so it can be found again if the same item was loaded.
    internal sealed class ItemBoneReference
    {
        private readonly Transform _root;
        private readonly string _path;
        private readonly int _category;
        private readonly int _id;

        private ItemBoneReference(Transform root, Transform bone, ListInfoBase item)
        {
            _root = root;
            _path = bone.GetPathFrom(root);
            _category = item.Category;
            _id = item.Id;
        }

        // Returns null if the bone is not a part of an item (e.g. body bones, these are never recreated)
        public static ItemBoneReference Create(Transform root, Transform bone)
        {
            ListInfoBase item = GetItem(bone);
            return item == null ? null : new ItemBoneReference(root, bone, item);
        }

        // Returns null if the item is gone or if there is a different item in its place
        public Transform Find()
        {
            Transform bone = _root.Find(_path);
            if (bone == null)
                return null;
            ListInfoBase item = GetItem(bone);
            return item != null && item.Category == _category && item.Id == _id ? bone : null;
        }

        private static ListInfoBase GetItem(Transform bone)
        {
            // Not using GetComponentInParent because it ignores inactive objects
            for (; bone != null; bone = bone.parent)
            {
                ListInfoComponent info = bone.GetComponent<ListInfoComponent>();
                if (info != null)
                    return info.data;
            }
            return null;
        }
    }
}
