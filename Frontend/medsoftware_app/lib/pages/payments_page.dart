import 'dart:convert';
import 'package:flutter/material.dart';
import '../services/api_service.dart';
import '../widgets/app_nav_drawer.dart';

class PaymentsPage extends StatefulWidget {
  static const routeName = '/payments';
  const PaymentsPage({super.key});

  @override
  State<PaymentsPage> createState() => _PaymentsPageState();
}

class _PaymentsPageState extends State<PaymentsPage> {
  final ApiService _api = ApiService();

  final TextEditingController _appointmentId = TextEditingController();
  final TextEditingController _patientId = TextEditingController();
  final TextEditingController _amount = TextEditingController(text: '100');
  final TextEditingController _cardNumber = TextEditingController();
  final TextEditingController _blikCode = TextEditingController();

  String _method = 'Cash';
  String _output = 'Tu pojawi się odpowiedź z endpointu';

  void _setOutput(dynamic value) {
    setState(() {
      _output = const JsonEncoder.withIndent('  ').convert(value);
    });
  }

  void _toast(String message) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(message)));
  }

  Future<void> _processPayment() async {
    try {
      final amount = double.tryParse(_amount.text.trim());
      if (amount == null) {
        _toast('Nieprawidłowa kwota');
        return;
      }

      final result = await _api.processPayment({
        'appointmentId': _appointmentId.text.trim(),
        'patientId': _patientId.text.trim(),
        'amount': amount,
        'method': _method,
        'cardNumber': _method == 'Card' ? _cardNumber.text.trim() : null,
        'blikCode': _method == 'BLIK' ? _blikCode.text.trim() : null,
      });

      _setOutput(result);
    } catch (e) {
      _toast(e.toString());
    }
  }

  Future<void> _loadByPatient() async {
    try {
      final result = await _api.getPaymentsByPatient(_patientId.text.trim());
      _setOutput(result);
    } catch (e) {
      _toast(e.toString());
    }
  }

  Future<void> _loadByAppointment() async {
    try {
      final result = await _api.getPaymentsByAppointment(_appointmentId.text.trim());
      _setOutput(result);
    } catch (e) {
      _toast(e.toString());
    }
  }

  Future<void> _loadProjection() async {
    try {
      final result = await _api.getPatientPaymentsProjection(_patientId.text.trim());
      _setOutput(result ?? {'message': 'Brak projekcji 404'});
    } catch (e) {
      _toast(e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      drawer: const AppNavDrawer(currentRoute: PaymentsPage.routeName),
      appBar: AppBar(title: const Text('Płatności')),
      body: ListView(
        padding: const EdgeInsets.all(12),
        children: [
          Card(
            child: Padding(
              padding: const EdgeInsets.all(12),
              child: Column(
                children: [
                  TextField(
                    controller: _appointmentId,
                    decoration: const InputDecoration(labelText: 'AppointmentId GUID'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _patientId,
                    decoration: const InputDecoration(labelText: 'PatientId GUID'),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _amount,
                    decoration: const InputDecoration(labelText: 'Amount'),
                    keyboardType: TextInputType.number,
                  ),
                  const SizedBox(height: 8),
                  DropdownButtonFormField<String>(
                    value: _method,
                    decoration: const InputDecoration(labelText: 'Method'),
                    items: const [
                      DropdownMenuItem(value: 'Cash', child: Text('Cash')),
                      DropdownMenuItem(value: 'Card', child: Text('Card')),
                      DropdownMenuItem(value: 'BLIK', child: Text('BLIK')),
                    ],
                    onChanged: (v) => setState(() => _method = v ?? 'Cash'),
                  ),
                  const SizedBox(height: 8),
                  if (_method == 'Card')
                    TextField(
                      controller: _cardNumber,
                      decoration: const InputDecoration(labelText: 'CardNumber'),
                    ),
                  if (_method == 'BLIK')
                    TextField(
                      controller: _blikCode,
                      decoration: const InputDecoration(labelText: 'BlikCode'),
                    ),
                  const SizedBox(height: 10),
                  Wrap(
                    spacing: 8,
                    runSpacing: 8,
                    children: [
                      ElevatedButton(
                        onPressed: _processPayment,
                        child: const Text('ProcessPayment'),
                      ),
                      OutlinedButton(
                        onPressed: _loadByPatient,
                        child: const Text('GetByPatient'),
                      ),
                      OutlinedButton(
                        onPressed: _loadByAppointment,
                        child: const Text('GetByAppointment'),
                      ),
                      OutlinedButton(
                        onPressed: _loadProjection,
                        child: const Text('GetProjection'),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 10),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(12),
              child: SelectableText(_output),
            ),
          ),
        ],
      ),
    );
  }
}