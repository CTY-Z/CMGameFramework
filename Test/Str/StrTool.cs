using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrTool
{
    public StrHelperBase strHelper;

    public string Format<T1>(string format, T1 args)
    {
        return strHelper.Format(format, args);
    }
}
