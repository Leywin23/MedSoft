import 'dart:convert';
import 'package:http/http.dart' as http;

class ApiException implements Exception {
  final int statusCode;
  final String body;

  ApiException(this.statusCode, this.body);

  @override
  String toString() => 'ApiException(statusCode: $statusCode, body: $body)';
}

class ApiService {
  final String baseUrl;
  final http.Client _client;

  ApiService({
    this.baseUrl = 'http://localhost:5134',
    http.Client? client,
  }) : _client = client ?? http.Client();

  Uri _url(String path) => Uri.parse('$baseUrl$path');

  Map<String, String> get _headers => {'Content-Type': 'application/json'};

  dynamic _decode(http.Response response) {
    if (response.body.isEmpty) return null;
    return jsonDecode(response.body);
  }

  dynamic _ok(http.Response response, List<int> okCodes) {
    if (!okCodes.contains(response.statusCode)) {
      throw ApiException(response.statusCode, response.body);
    }
    return _decode(response);
  }

  Future<List<dynamic>> getPatients() async {
    final r = await _client.get(_url('/api/Patient'));
    return (_ok(r, [200]) as List<dynamic>);
  }

  Future<Map<String, dynamic>> getPatientById(String id) async {
    final r = await _client.get(_url('/api/Patient/$id'));
    return (_ok(r, [200]) as Map<String, dynamic>);
  }

  Future<Map<String, dynamic>> createPatient(Map<String, dynamic> body) async {
    final r = await _client.post(
      _url('/api/Patient'),
      headers: _headers,
      body: jsonEncode(body),
    );
    return (_ok(r, [201]) as Map<String, dynamic>);
  }

  Future<Map<String, dynamic>> updatePatient(
    String id,
    Map<String, dynamic> body,
  ) async {
    final r = await _client.put(
      _url('/api/Patient/$id'),
      headers: _headers,
      body: jsonEncode(body),
    );
    return (_ok(r, [200]) as Map<String, dynamic>);
  }

  Future<void> deletePatient(String id) async {
    final r = await _client.delete(_url('/api/Patient/$id'));
    _ok(r, [204]);
  }

  Future<List<dynamic>> getAppointments() async {
    final r = await _client.get(_url('/api/Appointment'));
    return (_ok(r, [200]) as List<dynamic>);
  }

  Future<Map<String, dynamic>> getAppointmentById(String id) async {
    final r = await _client.get(_url('/api/Appointment/$id'));
    return (_ok(r, [200]) as Map<String, dynamic>);
  }

  Future<Map<String, dynamic>> createAppointment(
    Map<String, dynamic> body,
  ) async {
    final r = await _client.post(
      _url('/api/Appointment'),
      headers: _headers,
      body: jsonEncode(body),
    );
    return (_ok(r, [201]) as Map<String, dynamic>);
  }

  Future<Map<String, dynamic>> updateAppointment(
    String id,
    Map<String, dynamic> body,
  ) async {
    final r = await _client.put(
      _url('/api/Appointment/$id'),
      headers: _headers,
      body: jsonEncode(body),
    );
    return (_ok(r, [200]) as Map<String, dynamic>);
  }

  Future<void> deleteAppointment(String id) async {
    final r = await _client.delete(_url('/api/Appointment/$id'));
    _ok(r, [204]);
  }

  Future<Map<String, dynamic>> processPayment(
    Map<String, dynamic> body,
  ) async {
    final r = await _client.post(
      _url('/api/Payment/process'),
      headers: _headers,
      body: jsonEncode(body),
    );
    return (_ok(r, [200]) as Map<String, dynamic>);
  }

  Future<List<dynamic>> getPaymentsByPatient(String patientId) async {
    final r = await _client.get(_url('/api/Payment/patient/$patientId'));
    return (_ok(r, [200]) as List<dynamic>);
  }

  Future<List<dynamic>> getPaymentsByAppointment(String appointmentId) async {
    final r = await _client.get(_url('/api/Payment/appointment/$appointmentId'));
    return (_ok(r, [200]) as List<dynamic>);
  }

  Future<Map<String, dynamic>?> getPatientPaymentsProjection(
    String patientId,
  ) async {
    final r = await _client.get(
      _url('/api/Payment/projection/patient/$patientId'),
    );
    if (r.statusCode == 404) return null;
    return (_ok(r, [200]) as Map<String, dynamic>);
  }

  void dispose() {
    _client.close();
  }
}