using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace VmFunBase
{
    public abstract class VisionToolBase : IVisionTool
    {
        // 1. 自动处理通用属性
        public string ToolID { get; set; } = Guid.NewGuid().ToString();

        public Dictionary<string, object> Inputs { get; set; } = new Dictionary<string, object>();
        public Dictionary<string, object> Outputs { get; set; } = new Dictionary<string, object>();

        public Action ShowSettingWindowAction { get; set; }

        // ================= 【修复点在这里】 =================
        // ToolName 允许读写，并标记为 virtual，允许子类给它一个初始默认名字
        public virtual string ToolName { get; set; } = "未命名算子";

        // ToolType 是底层类型标识，绝不允许被修改，所以只保留 get
        public abstract string ToolType { get; }
        // ===================================================

        // 3. 强制子类必须实现的执行逻辑
        public abstract bool Run();

        // 4. 提供【默认的】序列化机制
        public virtual string SerializeParams()
        {
            return JsonConvert.SerializeObject(this);
        }

        public virtual void DeserializeParams(string jsonConfig)
        {
            if (string.IsNullOrEmpty(jsonConfig)) return;
            JsonConvert.PopulateObject(jsonConfig, this);
        }
    }
}