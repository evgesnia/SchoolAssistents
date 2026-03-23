<?php
include "db.php";

$dt = $_POST;


$teacherData = array(
    "id" => 0,
    "classroom"=>"Name",
    "objects"=>"rus",
);

$error1 = array(
    "error1Text"=>"empty",
    "isError1" => false
);

$tData = array(
    "teacherData" => $teacherData,
    "error1" => $error1
);
if ($dt['type'] == "logging"){
    if (isset($dt['login']) && isset($dt['password'])){
        $teachers = $db->query("SELECT * FROM `teachers` WHERE `login` = '{$dt['login']}'");

        if ($teachers->rowCount() == 1) 
        {
            $teacher = $teachers->fetch(PDO::FETCH_ASSOC);

            if (password_verify($dt['password'], $teacher['password'])) {
                $mentor = $db->query("SELECT * FROM `datateachers` WHERE `teacherid` = {$teacher['id']}")->fetch(PDO::FETCH_ASSOC);
                
                $tData["teacherData"]["id"] = $teacher['id'];
                $tData["teacherData"]["classroom"] = $mentor['classroom'];
                $tData["teacherData"]["objects"] = $mentor['objects'];
            } else {
                SetError("Password or teacher uncorrenct");
            }
        } else {
            SetError("Password or teacher uncorrenct");
        }
    }
} else
if ($dt['type'] == "register"){
    if (isset($dt['login']) && isset($dt['password1']) 
        && isset($dt['password2']) && isset($dt['classroom']) && isset($dt['objects'])){
        $teachers = $db->query("SELECT * FROM `teachers` WHERE `login` = '{$dt['login']}'");
        if ($teachers->rowCount() == 0){
            if ($dt['password1'] == $dt['password2']){
                $hash = password_hash($dt['password1'], PASSWORD_DEFAULT);
                //Создание пользователя
                $db->query("INSERT INTO `teachers`(`login`, `password`) VALUES ('{$dt['login']}','{$hash}')");
                //Создание данных об игроке
                $db->query("INSERT INTO `datateachers`(`teacherID`, `classroom`, `objects`)
                VALUES ({$db->lastInsertId()},'{$dt['classroom']}', '{$dt['objects']}')");
                
            }else{
                SetError("Password");
            }
        }else{
            SetError("teacher Exists");
        }
    }
} else
if ($dt['type'] == "save"){
    if (isset($dt['id']) && isset($dt['classroom'])) 
        {        
            $db->query("UPDATE datateachers SET classroom ='{$dt['classroom']}' WHERE userid = {$dt['id']}");    
        } else 
        {        
            SetError("Save Data");    
        }
    } else 
    {    
        SetError("Unknown data");
    }

function SetError($text){
    global $tData;
    $tData["teacherData"] = null;
    $tData["error1"]["isError1"] = true;
    $tData["error1"]["error1Text"] = "Error1: ".$text;
}

echo json_encode($tData, JSON_UNESCAPED_UNICODE);
?>