<?php
header('Content-Type: application/json; charset=utf-8');

$user   = "root";
$pass   = "";
$dbname = "register_db";

try {
    $db = new PDO("mysql:host=localhost;dbname=$dbname;charset=utf8", $user, $pass);
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);

    $sql = "SELECT DISTINCT objects 
            FROM datateachers
            WHERE objects IS NOT NULL AND objects <> ''
            ORDER BY objects ASC";

    $stmt = $db->prepare($sql);
    $stmt->execute();

    $objects = $stmt->fetchAll(PDO::FETCH_COLUMN);

    echo json_encode([
        "success" => true,
        "objects" => $objects
    ], JSON_UNESCAPED_UNICODE);
} catch (PDOException $e) {
    echo json_encode([
        "success" => false,
        "error"   => $e->getMessage()
    ], JSON_UNESCAPED_UNICODE);
}