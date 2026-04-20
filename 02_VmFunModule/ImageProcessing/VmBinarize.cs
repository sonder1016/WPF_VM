using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using OpenCvSharp;
using VmFunBase;

namespace VmFunModule
{
    public class VmBinarize : IVisionTool
    {
        // 1. 基础信息
        public string ToolID { get; set; } = Guid.NewGuid().ToString();
        public string ToolName { get; set; } = "二值化处理";
        public string ToolType => "VmBinarize";

        // 2. 输入输出字典
        public Dictionary<string, object> Inputs { get; set; } = new Dictionary<string, object>();
        public Dictionary<string, object> Outputs { get; set; } = new Dictionary<string, object>();

        // UI 相关委托（后端不关心具体实现，默认为 null）
        public Action ShowSettingWindowAction { get; set; }

        // ================= 算子专属参数 =================
        public double ThresholdValue { get; set; } = 128;
        // ================================================

        // 3. 核心执行逻辑
        public bool Run()
        {
            // 检查输入端有没有连上叫 "InImage" 的图像
            if (!Inputs.ContainsKey("InImage") || Inputs["InImage"] == null)
            {
                // 可以加个日志：Console.WriteLine("二值化算子缺少输入图像");
                return false;
            }

            Mat src = (Mat)Inputs["InImage"];
            if (src.Empty()) return false;

            Mat dst = new Mat();

            // 如果是彩图先转灰度（简单防护）
            if (src.Channels() == 3)
            {
                Mat gray = new Mat();
                Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
                Cv2.Threshold(gray, dst, ThresholdValue, 255, ThresholdTypes.Binary);
            }
            else
            {
                Cv2.Threshold(src, dst, ThresholdValue, 255, ThresholdTypes.Binary);
            }

            // 将处理后的图像放入输出字典，供下一个算子使用
            Outputs["OutImage"] = dst;
            return true;
        }

        // 4. 参数的保存与读取
        public string SerializeParams()
        {
            // 把内部参数打包成 JSON
            return JsonConvert.SerializeObject(new { ThresholdValue = this.ThresholdValue });
        }

        public void DeserializeParams(string jsonConfig)
        {
            if (string.IsNullOrEmpty(jsonConfig)) return;

            // 从 JSON 中恢复参数
            var config = JsonConvert.DeserializeObject<dynamic>(jsonConfig);
            if (config != null && config.ThresholdValue != null)
            {
                ThresholdValue = (double)config.ThresholdValue;
            }
        }
    }
}