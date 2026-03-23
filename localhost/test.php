<?php
include "db.php";

header('Content-Type: application/json; charset=utf-8');

$dt = $_POST;

$response = array(
    "isError" => false,
    "errorText" => "",
    "tests" => array()
);

if (!isset($dt['type'])) {
    $response["isError"] = true;
    $response["errorText"] = "type is required";
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}

$type = $dt['type'];

if ($type === 'getTests') {

    if (!isset($dt['objects']) || $dt['objects'] === "") {
        $response["isError"] = true;
        $response["errorText"] = "objects is required";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    $objects = $dt['objects'];

    
    $stmt = $db->prepare("
        SELECT 
            id,
            class,
            opisanie,
            number,
            object
        FROM test
        WHERE object = :obj
        ORDER BY number ASC
    ");
    $stmt->execute([':obj' => $objects]);
    $tests = $stmt->fetchAll(PDO::FETCH_ASSOC);

    if (!$tests) {
        $response["tests"] = array();
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    $testIds = array_column($tests, 'id');

    $inPlaceholders = implode(',', array_fill(0, count($testIds), '?'));

    $exStmt = $db->prepare("
        SELECT 
            id,
            idEx,
            trueAnswer,
            falseAnswer,
            name,
            ex
        FROM exercise
        WHERE idEx IN ($inPlaceholders)
        ORDER BY idEx ASC, id ASC
    ");
    $exStmt->execute($testIds);
    $exercises = $exStmt->fetchAll(PDO::FETCH_ASSOC);

    $exByTest = array();
    foreach ($exercises as $ex) {
        $tid = $ex['idEx'];
        if (!isset($exByTest[$tid])) {
            $exByTest[$tid] = array();
        }
        $exByTest[$tid][] = $ex;
    }

    foreach ($tests as &$t) {
        $tid = $t['id'];
        if (isset($exByTest[$tid])) {
            $t['exercises'] = $exByTest[$tid];
        } else {
            $t['exercises'] = array();
        }
    }
    unset($t);

    $response["tests"] = $tests;
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}

if ($type === 'saveToCreateTest') {

    if (!isset($dt['namePrefab']) || $dt['namePrefab'] === '') {
        $response["isError"] = true;
        $response["errorText"] = "namePrefab is required";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    if (!isset($dt['teacherID']) || $dt['teacherID'] === '') {
        $response["isError"] = true;
        $response["errorText"] = "teacherID is required";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    if (!isset($dt['class']) || $dt['class'] === '') {
        $response["isError"] = true;
        $response["errorText"] = "class is required";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    if (!isset($dt['idtest']) || $dt['idtest'] === '') {
        $response["isError"] = true;
        $response["errorText"] = "idtest is required";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    $namePrefab = $dt['namePrefab'];
    $teacherID  = (int)$dt['teacherID'];
    $classText  = $dt['class'];
    $idtest     = (int)$dt['idtest'];

    try {

        $stmt = $db->prepare("
            SELECT e.ex, e.trueAnswer, e.falseAnswer, t.opisanie
            FROM exercise e
            JOIN test t ON t.id = e.idEx
            WHERE e.name = :namePrefab
            LIMIT 1
        ");
        $stmt->execute([':namePrefab' => $namePrefab]);
        $row = $stmt->fetch(PDO::FETCH_ASSOC);

        if (!$row) {
            $response["isError"] = true;
            $response["errorText"] = "Exercise with given name not found";
            echo json_encode($response, JSON_UNESCAPED_UNICODE);
            exit;
        }

        $ins = $db->prepare("
            INSERT INTO createtest (idTeacher, class, idtest, ex, trueAnswer, falseAnswer, opisanie)
            VALUES (:idTeacher, :class, :idtest, :ex, :trueAnswer, :falseAnswer, :opisanie)
        ");
        $ins->execute([
            ':idTeacher'   => $teacherID,
            ':class'       => $classText,
            ':idtest'      => $idtest,
            ':ex'          => $row['ex'],
            ':trueAnswer'  => $row['trueAnswer'],
            ':falseAnswer' => $row['falseAnswer'],
            ':opisanie'    => $row['opisanie']
        ]);

        $response["isError"] = false;
        $response["errorText"] = "";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;

    } catch (Exception $e) {
        $response["isError"] = true;
        $response["errorText"] = "DB error: " . $e->getMessage();
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }
}

if ($type === 'getNextIdTest') {

    if (!isset($dt['teacherID']) || $dt['teacherID'] === '') {
        $response["isError"] = true;
        $response["errorText"] = "teacherID is required";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    $teacherID = (int)$dt['teacherID'];

    try {
        $stmt = $db->prepare("
            SELECT MAX(idtest) AS max_idtest
            FROM createtest
            WHERE idTeacher = :idTeacher
        ");
        $stmt->execute([':idTeacher' => $teacherID]);
        $row = $stmt->fetch(PDO::FETCH_ASSOC);

        $maxIdtest = $row && $row['max_idtest'] !== null ? (int)$row['max_idtest'] : 0;
        $nextIdtest = $maxIdtest + 1;

        $response = array(
            "isError"  => false,
            "errorText"=> "",
            "idtest"   => $nextIdtest
        );
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;

    } catch (Exception $e) {
        $response["isError"] = true;
        $response["errorText"] = "DB error: " . $e->getMessage();
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }
}

$response["isError"] = true;
$response["errorText"] = "Unknown request type: " . $type;
echo json_encode($response, JSON_UNESCAPED_UNICODE);
exit;