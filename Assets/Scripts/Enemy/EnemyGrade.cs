using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGrade : MonoBehaviour
{
    [Header ("Only edit in Enemies, else { bug++ }")]
    public int grade = 0;
    [Header ("Only edit in GM, esle { bug++ }")]
    public int currentGradePhase = 0;
}
