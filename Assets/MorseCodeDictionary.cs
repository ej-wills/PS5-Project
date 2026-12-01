using System.Collections.Generic;
using UnityEngine;


public class MorseCodeDictionary : MonoBehaviour
{
    public Dictionary<string, string> translation = new Dictionary<string, string>()
  {
        {"A",  ".-"},
        {"B", "-..." },
        {"C", "-.-."},
        {"D", "-.." },
        {"E", "." },
        {"F", "..-." },
        {"G", "--." },
        {"H", "...." },
        {"I", ".." },
        {"J", ".---" },
        {"K", "-.-" },
        {"L", ".-.." },
        {"M","--" },
        {"N", "-." },
        {"O", "---" },
        {"P", ".--." },
        {"Q", "--.-" },
        {"R", ".-." },
        {"S", "..." },
        {"T", "-" },
        {"U", "..-" },
        {"V", "...-" },
        {"W", ".--"},
        {"X", "-..-" },
        {"Y", "-.--" },
        {"Z", "--.." },
  };
}
