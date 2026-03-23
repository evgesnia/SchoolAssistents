<?php
// save_answer.php
header('Content-Type: application/json; charset=utf-8');

$user = "root";
$pass = "";
$dbname = "register_db";

try {
    $db = new PDO('mysql:host=localhost;dbname='.$dbname.';charset=utf8', $user, $pass);
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    echo json_encode(["status" => "error", "message" => "DB error: ".$e->getMessage()]);
    exit;
}

$id_user        = isset($_POST['id_user'])        ? intval($_POST['id_user'])        : 0;
$id_createtest  = isset($_POST['id_createtest'])  ? intval($_POST['id_createtest'])  : 0;
$answer         = isset($_POST['answer'])         ? trim($_POST['answer'])           : "";

if ($id_user <= 0 || $id_createtest <= 0) {
    echo json_encode(["status" => "error", "message" => "id_user or id_createtest missing"]);
    exit;
}


$sqlCheck = "SELECT id FROM scheduledtest WHERE id_user = :id_user AND id_createtest = :id_createtest";
$stmt = $db->prepare($sqlCheck);
$stmt->bindValue(':id_user', $id_user, PDO::PARAM_INT);
$stmt->bindValue(':id_createtest', $id_createtest, PDO::PARAM_INT);
$stmt->execute();
$existing = $stmt->fetch(PDO::FETCH_ASSOC);

if ($existing) {
    $sqlUpdate = "UPDATE scheduledtest SET answer = :answer WHERE id = :id";
    $stmtUp = $db->prepare($sqlUpdate);
    $stmtUp->bindValue(':answer', $answer, PDO::PARAM_STR);
    $stmtUp->bindValue(':id', $existing['id'], PDO::PARAM_INT);
    $stmtUp->execute();
    echo json_encode(["status" => "ok", "mode" => "update"]);
} else {
    $sqlInsert = "
        INSERT INTO scheduledtest (id_createtest, id_user, answer) 
        VALUES (:id_createtest, :id_user, :answer)
    ";
    $stmtIns = $db->prepare($sqlInsert);
    $stmtIns->bindValue(':id_createtest', $id_createtest, PDO::PARAM_INT);
    $stmtIns->bindValue(':id_user', $id_user, PDO::PARAM_INT);
    $stmtIns->bindValue(':answer', $answer, PDO::PARAM_STR);
    $stmtIns->execute();
    echo json_encode(["status" => "ok", "mode" => "insert"]);
}