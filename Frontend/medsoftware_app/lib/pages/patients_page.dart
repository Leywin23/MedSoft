import 'dart:convert';
import 'package:flutter/material.dart';
import '../services/api_service.dart';
import '../widgets/app_nav_drawer.dart';

class PatientsPage extends StatefulWidget {
  static const routeName = '/patients';
  const PatientsPage({super.key});

  @override
  State<PatientsPage> createState() => _PatientsPageState();
}

class _PatientsPageState extends State<PatientsPage> {
  final ApiService _api = ApiService();
  List<dynamic> _patients = [];
  bool _loading = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      _patients = await _api.getPatients();
    } catch (e) {
      _error = e.toString();
    }
    if (mounted) setState(() => _loading = false);
  }

  void _toast(String message) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(message)));
  }

  Future<void> _showDetails(String id) async {
    try {
      final p = await _api.getPatientById(id);
      final pretty = const JsonEncoder.withIndent('  ').convert(p);
      if (!mounted) return;
      showDialog(
        context: context,
        builder: (_) => AlertDialog(
          title: const Text('Szczegóły pacjenta'),
          content: SingleChildScrollView(child: Text(pretty)),
          actions: [
            TextButton(onPressed: () => Navigator.pop(context), child: const Text('OK')),
          ],
        ),
      );
    } catch (e) {
      _toast(e.toString());
    }
  }

  Future<void> _createPatient() async {
    final first = TextEditingController();
    final last = TextEditingController();
    final pesel = TextEditingController();
    final dob = TextEditingController(text: '1990-01-01');
    final guardianName = TextEditingController();
    final guardianPhone = TextEditingController();

    await showDialog(
      context: context,
      builder: (_) => AlertDialog(
        title: const Text('Nowy pacjent'),
        content: SingleChildScrollView(
          child: Column(
            children: [
              TextField(controller: first, decoration: const InputDecoration(labelText: 'FirstName')),
              const SizedBox(height: 8),
              TextField(controller: last, decoration: const InputDecoration(labelText: 'LastName')),
              const SizedBox(height: 8),
              TextField(controller: pesel, decoration: const InputDecoration(labelText: 'PESEL')),
              const SizedBox(height: 8),
              TextField(controller: dob, decoration: const InputDecoration(labelText: 'DateOfBirth yyyy-MM-dd')),
              const SizedBox(height: 8),
              TextField(controller: guardianName, decoration: const InputDecoration(labelText: 'GuardianName opcjonalnie')),
              const SizedBox(height: 8),
              TextField(controller: guardianPhone, decoration: const InputDecoration(labelText: 'GuardianPhone opcjonalnie')),
            ],
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: const Text('Anuluj')),
          ElevatedButton(
            onPressed: () async {
              try {
                await _api.createPatient({
                  'firstName': first.text.trim(),
                  'lastName': last.text.trim(),
                  'pesel': pesel.text.trim(),
                  'dateOfBirth': dob.text.trim(),
                  'guardianName': guardianName.text.trim().isEmpty ? null : guardianName.text.trim(),
                  'guardianPhone': guardianPhone.text.trim().isEmpty ? null : guardianPhone.text.trim(),
                });
                if (!mounted) return;
                Navigator.pop(context);
                _toast('Dodano pacjenta');
                _load();
              } catch (e) {
                _toast(e.toString());
              }
            },
            child: const Text('Zapisz'),
          ),
        ],
      ),
    );
  }

  Future<void> _updatePatient(Map<String, dynamic> p) async {
    final id = (p['id'] ?? '').toString();
    if (id.isEmpty) return;

    final first = TextEditingController(text: (p['firstName'] ?? '').toString());
    final last = TextEditingController(text: (p['lastName'] ?? '').toString());
    final pesel = TextEditingController(text: (p['pesel'] ?? '').toString());
    final dob = TextEditingController(text: (p['dateOfBirth'] ?? '').toString());

    await showDialog(
      context: context,
      builder: (_) => AlertDialog(
        title: const Text('Edycja pacjenta'),
        content: SingleChildScrollView(
          child: Column(
            children: [
              TextField(controller: first, decoration: const InputDecoration(labelText: 'FirstName')),
              const SizedBox(height: 8),
              TextField(controller: last, decoration: const InputDecoration(labelText: 'LastName')),
              const SizedBox(height: 8),
              TextField(controller: pesel, decoration: const InputDecoration(labelText: 'PESEL')),
              const SizedBox(height: 8),
              TextField(controller: dob, decoration: const InputDecoration(labelText: 'DateOfBirth yyyy-MM-dd')),
            ],
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: const Text('Anuluj')),
          ElevatedButton(
            onPressed: () async {
              try {
                await _api.updatePatient(id, {
                  'firstName': first.text.trim(),
                  'lastName': last.text.trim(),
                  'pesel': pesel.text.trim(),
                  'dateOfBirth': dob.text.trim(),
                });
                if (!mounted) return;
                Navigator.pop(context);
                _toast('Zaktualizowano pacjenta');
                _load();
              } catch (e) {
                _toast(e.toString());
              }
            },
            child: const Text('Zapisz'),
          ),
        ],
      ),
    );
  }

  Future<void> _deletePatient(String id) async {
    try {
      await _api.deletePatient(id);
      _toast('Usunięto pacjenta');
      _load();
    } catch (e) {
      _toast(e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      drawer: const AppNavDrawer(currentRoute: PatientsPage.routeName),
      appBar: AppBar(
        title: const Text('Pacjenci'),
        actions: [IconButton(onPressed: _load, icon: const Icon(Icons.refresh))],
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: _createPatient,
        child: const Icon(Icons.add),
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView.builder(
                    padding: const EdgeInsets.all(12),
                    itemCount: _patients.length,
                    itemBuilder: (_, i) {
                      final p = _patients[i] as Map<String, dynamic>;
                      final id = (p['id'] ?? '').toString();
                      return Card(
                        margin: const EdgeInsets.only(bottom: 10),
                        child: ListTile(
                          contentPadding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
                          title: Text('${p['firstName']} ${p['lastName']}'),
                          subtitle: Text('PESEL: ${p['pesel']} • Status: ${p['status']}'),
                          onTap: id.isEmpty ? null : () => _showDetails(id),
                          trailing: PopupMenuButton<String>(
                            onSelected: (v) {
                              if (v == 'edit') _updatePatient(p);
                              if (v == 'delete' && id.isNotEmpty) _deletePatient(id);
                            },
                            itemBuilder: (_) => const [
                              PopupMenuItem(value: 'edit', child: Text('Edytuj')),
                              PopupMenuItem(value: 'delete', child: Text('Usuń')),
                            ],
                          ),
                        ),
                      );
                    },
                  ),
                ),
    );
  }
}