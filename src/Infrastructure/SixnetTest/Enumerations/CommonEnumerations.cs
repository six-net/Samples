using System;

namespace SixnetTest.Enumerations
{
    #region 程序

    #region 程序终端

    /// <summary>
    /// 程序终端
    /// </summary>
    [Flags]
    public enum AppTerminal
    {
        /// <summary>
        /// 管理面板
        /// </summary>
        Console = 2
    } 

    #endregion

    #region 程序分类

    /// <summary>
    /// 程序分类
    /// </summary>
    [Flags]
    public enum AppCategory
    {
        /// <summary>
        /// 服务中心
        /// </summary>
        Central = 2
    }

    #endregion

    #region 程序版本

    /// <summary>
    /// 程序版本
    /// </summary>
    [Flags]
    public enum AppEdition
    {
        /// <summary>
        /// 基础版
        /// </summary>
        Basic = 2,
        /// <summary>
        /// 标准版
        /// </summary>
        Standard = 4,
        /// <summary>
        /// 旗舰版
        /// </summary>
        Ultimate = 8
    }

    #endregion

    #endregion

    #region 性别

    /// <summary>
    /// 性别
    /// </summary>
    public enum Gender
    {
        /// <summary>
        /// 男
        /// </summary>
        Man = 1,
        /// <summary>
        /// 女
        /// </summary>
        Woman = 2
    }

    #endregion

    #region 关系数据变更方式

    /// <summary>
    /// 关系数据变更方式
    /// </summary>
    public enum RelationDataChangeMethod
    {
        /// <summary>
        /// 增量
        /// </summary>
        Increment = 1,
        /// <summary>
        /// 全量覆盖
        /// </summary>
        FullCover = 2
    }

    #endregion
}
