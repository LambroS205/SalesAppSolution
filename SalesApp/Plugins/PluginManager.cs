using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SalesApp.Interfaces;

namespace SalesApp.Plugins
{
    public static class PluginManager
    {
        // Danh sách Plugin Giảm giá
        public static List<IDiscountPlugin> ActiveDiscountPlugins { get; private set; } = new List<IDiscountPlugin>();

        // Danh sách Plugin Thuế mới
        public static List<ITaxPlugin> ActiveTaxPlugins { get; private set; } = new List<ITaxPlugin>();

        public static void LoadPlugin(string dllPath)
        {
            if (!File.Exists(dllPath))
                throw new FileNotFoundException("Không tìm thấy file Plugin!");

            try
            {
                Assembly pluginAssembly = Assembly.LoadFrom(dllPath);
                int loadedCount = 0;

                // 1. Quét các class implement IDiscountPlugin
                var discountTypes = pluginAssembly.GetTypes()
                    .Where(t => typeof(IDiscountPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach (var type in discountTypes)
                {
                    var plugin = (IDiscountPlugin?)Activator.CreateInstance(type);
                    if (plugin != null && !ActiveDiscountPlugins.Any(p => p.PluginName == plugin.PluginName))
                    {
                        ActiveDiscountPlugins.Add(plugin);
                        loadedCount++;
                    }
                }

                // 2. Quét các class implement ITaxPlugin
                var taxTypes = pluginAssembly.GetTypes()
                    .Where(t => typeof(ITaxPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach (var type in taxTypes)
                {
                    var plugin = (ITaxPlugin?)Activator.CreateInstance(type);
                    if (plugin != null && !ActiveTaxPlugins.Any(p => p.TaxName == plugin.TaxName))
                    {
                        ActiveTaxPlugins.Add(plugin);
                        loadedCount++;
                    }
                }

                if (loadedCount == 0)
                {
                    throw new Exception("File DLL không chứa Plugin hợp lệ hoặc các Plugin này đã được nạp rồi.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi nạp Plugin: " + ex.Message);
            }
        }
    }
}