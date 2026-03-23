<?php

header('Content-Type: application/json; charset=utf-8');

$user   = "root";
$pass   = "";
$dbname = "register_db";

try {
    $db = new PDO("mysql:host=localhost;dbname=$dbname;charset=utf8", $user, $pass);
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);

    $sql = "SELECT DISTINCT CAST(statysTest AS CHAR) AS statysTest
            FROM scheduledtest
            WHERE statysTest IS NOT NULL
            ORDER BY statysTest ASC";

    $stmt = $db->prepare($sql);
    $stmt->execute();

    $statysTest = $stmt->fetchAll(PDO::FETCH_COLUMN);

    echo json_encode([
        "success"    => true,
        "statysTest" => $statysTest
    ], JSON_UNESCAPED_UNICODE);
} catch (PDOException $e) {
    echo json_encode([
        "success" => false,
        "error"   => $e->getMessage()
    ], JSON_UNESCAPED_UNICODE);
}