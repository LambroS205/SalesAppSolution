using System;
using System.IO;
using System.Linq;
using System.Reflection;
using SalesApp.Interfaces;

namespace SalesApp.Plugins
{
    /// <summary>
    /// Lớp này chịu trách nhiệm Load file .dll lúc runtime (khi app đang chạy)
    /// Sử dụng kỹ thuật Reflection để tìm các class implement IDiscountPlugin.
    /// </summary>
    public static class PluginManager
    {
        // Lưu trữ Plugin đang được kích hoạt trong hệ thống
        public static IDiscountPlugin? CurrentDiscountPlugin { get; private set; }

        public static void LoadPlugin(string dllPath)
        {
            if (!File.Exists(dllPath))
                throw new FileNotFoundException("Không tìm thấy file Plugin!");

            try
            {
                // Nạp file .dll vào bộ nhớ
                Assembly pluginAssembly = Assembly.LoadFrom(dllPath);

                // Tìm class đầu tiên trong file .dll có implement IDiscountPlugin
                var pluginType = pluginAssembly.GetTypes()
                    .FirstOrDefault(t => typeof(IDiscountPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                if (pluginType != null)
                {
                    // Khởi tạo đối tượng từ class đó và gán vào biến toàn cục
                    CurrentDiscountPlugin = (IDiscountPlugin?)Activator.CreateInstance(pluginType);
                }
                else
                {
                    throw new Exception("File DLL không chứa Plugin hợp lệ (không implement IDiscountPlugin).");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi nạp Plugin: " + ex.Message);
            }
        }
    }
}