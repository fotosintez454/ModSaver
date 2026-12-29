using System;
using System.Linq;
using UnityEngine;

public class CategoryBuilder
{
    public static void Create(string name, string description, Sprite icon)
    {
        CatalogBehaviour manager = UnityEngine.Object.FindObjectOfType<CatalogBehaviour>();
        if (manager == null)
        {
            Debug.LogError("CatalogBehaviour not found in scene!");
            return;
        }

        bool exists = manager.Catalog.Categories.Any(c => c.name == name);
        if (exists) return;

        Category category = ScriptableObject.CreateInstance<Category>();
        category.name = name;
        category.Description = description;
        category.Icon = icon;

        Category[] categories = manager.Catalog.Categories;
        Array.Resize(ref categories, categories.Length + 1);
        categories[categories.Length - 1] = category;
        manager.Catalog.Categories = categories;

        Debug.Log($"Category '{name}' created successfully!");
    }
}
