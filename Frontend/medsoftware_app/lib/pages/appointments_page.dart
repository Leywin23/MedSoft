import 'dart:convert';
import 'package:flutter/material.dart';
import '../services/api_service.dart';
import '../widgets/app_nav_drawer.dart';

class AppointmentsPage extends StatefulWidget {
  static const routeName = '/appointments';
  const AppointmentsPage({super.key});

  @override
  State<AppointmentsPage> createState() => _AppointmentsPageState();
}

class _AppointmentsPageState extends State<AppointmentsPage> {
  final ApiService _api = ApiService();
  List<dynamic> _appointments = [];
  bool _loading = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  void _toast(String message) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(message)));
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      _appointments = await _api.getAppointments();
    } catch (e) {
      _error = e.toString();
    }
    if (mounted) setState(() => _loading = false);
  }

  Future<void> _showDetails(String id) async {
    try {
      final a = await _api.getAppointmentById(id);
      final pretty = const JsonEncoder.withIndent('  ').convert(a);
      if (!mounted) return;
      showDialog(
        context: context,
        builder: (_) => AlertDialog(
          title: const Text('Szczegóły wizyty'),
          content: SingleChildScrollView(child: Text(pretty)),
          actions: [TextButton(onPressed: () => Navigator.pop(context), child: const Text('OK'))],
        ),
      );
    } catch (e) {
      _toast(e.toString());
    }
  }

  Future<void> _createAppointment() async {
    final patientId = TextEditingController();
    final date = TextEditingController(text: DateTime.now().add(const Duration(days: 1)).toIso8601String());
    final practitioner = TextEditingController();
    final notes = TextEditingController();
    final room = TextEditingController(text: 'A-101');
    final link = TextEditingController();
    bool isOnline = false;
    bool isUrgent = false;

    await showDialog(
      context: context,
      builder: (_) => StatefulBuilder(
        builder: (context, setLocal) => AlertDialog(
          title: const Text('Nowa wizyta'),
          content: SingleChildScrollView(
            child: Column(
              children: [
                TextField(controller: patientId, decoration: const InputDecoration(labelText: 'PatientId GUID')),
                const SizedBox(height: 8),
                TextField(controller: date, decoration: const InputDecoration(labelText: 'Date ISO, np 2026-05-20T14:30:00')),
                const SizedBox(height: 8),
                TextField(controller: practitioner, decoration: const InputDecoration(labelText: 'PractitionerName')),
                const SizedBox(height: 8),
                TextField(controller: notes, decoration: const InputDecoration(labelText: 'Notes')),
                const SizedBox(height: 8),
                SwitchListTile(
                  value: isOnline,
                  onChanged: (v) => setLocal(() => isOnline = v),
                  title: const Text('IsOnline'),
                ),
                if (!isOnline) ...[
                  TextField(controller: room, decoration: const InputDecoration(labelText: 'RoomNumber')),
                  const SizedBox(height: 8),
                ],
                if (isOnline) ...[
                  TextField(controller: link, decoration: const InputDecoration(labelText: 'OnlineLink')),
                  const SizedBox(height: 8),
                ],
                SwitchListTile(
                  value: isUrgent,
                  onChanged: (v) => setLocal(() => isUrgent = v),
                  title: const Text('IsUrgent'),
                ),
              ],
            ),
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(context), child: const Text('Anuluj')),
            ElevatedButton(
              onPressed: () async {
                try {
                  await _api.createAppointment({
                    'patientId': patientId.text.trim(),
                    'date': date.text.trim(),
                    'practitionerName': practitioner.text.trim(),
                    'notes': notes.text.trim().isEmpty ? null : notes.text.trim(),
                    'isUrgent': isUrgent,
                    'isOnline': isOnline,
                    'roomNumber': isOnline ? null : room.text.trim(),
                    'onlineLink': isOnline ? link.text.trim() : null,
                  });
                  if (!mounted) return;
                  Navigator.pop(context);
                  _toast('Dodano wizytę');
                  _load();
                } catch (e) {
                  _toast(e.toString());
                }
              },
              child: const Text('Zapisz'),
            ),
          ],
        ),
      ),
    );
  }

  Future<void> _updateAppointment(Map<String, dynamic> a) async {
    final id = (a['id'] ?? '').toString();
    if (id.isEmpty) return;

    final practitioner = TextEditingController(text: (a['practitionerName'] ?? '').toString());
    final notes = TextEditingController(text: (a['notes'] ?? '').toString());

    await showDialog(
      context: context,
      builder: (_) => AlertDialog(
        title: const Text('Edycja wizyty'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(controller: practitioner, decoration: const InputDecoration(labelText: 'PractitionerName')),
            const SizedBox(height: 8),
            TextField(controller: notes, decoration: const InputDecoration(labelText: 'Notes')),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: const Text('Anuluj')),
          ElevatedButton(
            onPressed: () async {
              try {
                await _api.updateAppointment(id, {
                  'practitionerName': practitioner.text.trim(),
                  'notes': notes.text.trim(),
                });
                if (!mounted) return;
                Navigator.pop(context);
                _toast('Zaktualizowano wizytę');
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

  Future<void> _deleteAppointment(String id) async {
    try {
      await _api.deleteAppointment(id);
      _toast('Usunięto wizytę');
      _load();
    } catch (e) {
      _toast(e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      drawer: const AppNavDrawer(currentRoute: AppointmentsPage.routeName),
      appBar: AppBar(
        title: const Text('Wizyty'),
        actions: [IconButton(onPressed: _load, icon: const Icon(Icons.refresh))],
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: _createAppointment,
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
                    itemCount: _appointments.length,
                    itemBuilder: (_, i) {
                      final a = _appointments[i] as Map<String, dynamic>;
                      final id = (a['id'] ?? '').toString();
                      return Card(
                        margin: const EdgeInsets.only(bottom: 10),
                        child: ListTile(
                          contentPadding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
                          title: Text('${a['practitionerName']}'),
                          subtitle: Text('Patient: ${a['patientId']} • Date: ${a['date']}'),
                          onTap: id.isEmpty ? null : () => _showDetails(id),
                          trailing: PopupMenuButton<String>(
                            onSelected: (v) {
                              if (v == 'edit') _updateAppointment(a);
                              if (v == 'delete' && id.isNotEmpty) _deleteAppointment(id);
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