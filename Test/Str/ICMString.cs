using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICMString
{
    public string Format<T1>(string format, T1 arg1);
}
