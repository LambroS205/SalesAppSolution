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
        // Sử dụng List để lưu trữ TẤT CẢ các Plugin đang được kích hoạt
        public static List<IDiscountPlugin> ActiveDiscountPlugins { get; private set; } = new List<IDiscountPlugin>();

        public static void LoadPlugin(string dllPath)
        {
            if (!File.Exists(dllPath))
                throw new FileNotFoundException("Không tìm thấy file Plugin!");

            try
            {
                Assembly pluginAssembly = Assembly.LoadFrom(dllPath);

                // Tìm TẤT CẢ các class trong file .dll có implement IDiscountPlugin
                var pluginTypes = pluginAssembly.GetTypes()
                    .Where(t => typeof(IDiscountPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                int loadedCount = 0;
                foreach (var type in pluginTypes)
                {
                    var plugin = (IDiscountPlugin?)Activator.CreateInstance(type);
                    if (plugin != null)
                    {
                        // Kiểm tra để tránh nạp trùng lặp một Plugin nhiều lần
                        if (!ActiveDiscountPlugins.Any(p => p.PluginName == plugin.PluginName))
                        {
                            ActiveDiscountPlugins.Add(plugin);
                            loadedCount++;
                        }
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