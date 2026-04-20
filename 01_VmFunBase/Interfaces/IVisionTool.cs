using System;
using System.Collections.Generic;

namespace VmFunBase
{
    /// <summary>
    /// 视觉算子基础接口，所有具体算法模块必须实现此接口
    /// </summary>
    public interface IVisionTool
    {
        // ================= 1. 基础信息与映射 (Name映射) =================

        /// <summary>
        /// 算子实例的唯一ID (GUID)。
        /// 作用：连线引擎在查找上游输出、保存流程文档时，强依赖此ID，不可重复。
        /// </summary>
        string ToolID { get; set; }

        /// <summary>
        /// 用户可自定义的显示名称 (例如："主相机_二值化01")
        /// </summary>
        string ToolName { get; set; }

        /// <summary>
        /// 算子类型标识 (例如："BinarizeTool")。
        /// 作用：读取存档时用于反射创建实例；UI层也可根据此字段匹配对应的参数面板。
        /// </summary>
        string ToolType { get; }


        // ================= 2. 输入源和输出源 =================

        /// <summary>
        /// 输入端口集合。Key: 端口名称 (如 "InputImage")，Value: 传入的数据 (如 Mat 对象)
        /// </summary>
        Dictionary<string, object> Inputs { get; set; }

        /// <summary>
        /// 输出端口集合。Key: 端口名称 (如 "OutputImage")，Value: 处理后的数据
        /// </summary>
        Dictionary<string, object> Outputs { get; set; }


        // ================= 3. 核心执行逻辑 =================

        /// <summary>
        /// 引擎调用的核心运行方法
        /// </summary>
        /// <returns>执行成功返回 true，发生异常或条件不满足返回 false</returns>
        bool Run();


        // ================= 4. UI 显示层联动 =================

        /// <summary>
        /// 唤起算子配置面板的委托。
        /// 为什么用 Action？因为基类不能引用 WPF (不能写 Window w = new Window())。
        /// UI层在实例化算子时，会将弹窗方法“挂载”到这个 Action 上，算子只需 Invoke 即可。
        /// </summary>
        Action ShowSettingWindowAction { get; set; }


        // ================= 5. 算子的保存读取 (序列化) =================

        /// <summary>
        /// 序列化：将算子内部的设置参数（如阈值、颜色等）转换为字符串（推荐使用 JSON 格式）。
        /// 引擎在保存整个流程图时会调用此方法。
        /// </summary>
        /// <returns>序列化后的配置字符串</returns>
        string SerializeParams();

        /// <summary>
        /// 反序列化：从字符串（JSON）中恢复算子的设置参数。
        /// 引擎在打开工程文件时调用此方法。
        /// </summary>
        /// <param name="jsonConfig">保存的配置字符串</param>
        void DeserializeParams(string jsonConfig);
    }
}