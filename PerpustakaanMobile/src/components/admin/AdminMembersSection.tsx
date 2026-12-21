import { SymbolView } from 'expo-symbols';
import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  ActivityIndicator,
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';

import { ThemedText } from '@/components/themed-text';
import { Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';
import { getUsers, User } from '@/services/api';

interface AdminMembersSectionProps {
  token: string;
}

type RoleFilter = 'all' | 'member' | 'admin';

const ROLE_FILTERS: { key: RoleFilter; label: string }[] = [
  { key: 'all', label: 'Semua' },
  { key: 'member', label: 'Anggota' },
  { key: 'admin', label: 'Admin' },
];

function getInitials(name: string): string {
  const parts = name.trim().split(/\s+/).filter(Boolean);
  if (parts.length === 0) return 'U';
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return (parts[0][0] + parts[1][0]).toUpperCase();
}

/**
 * Admin view displaying registered library members and administrators with search and role filter.
 */
export function AdminMembersSection({ token }: AdminMembersSectionProps) {
  const theme = useTheme();

  const [members, setMembers] = useState<User[]>([]);
  const [search, setSearch] = useState('');
  const [roleFilter, setRoleFilter] = useState<RoleFilter>('all');
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState('');

  const loadMembers = useCallback(
    async (isRefresh = false) => {
      try {
        setError('');
        if (isRefresh) {
          setRefreshing(true);
        } else {
          setLoading(true);
        }
        const res = await getUsers(token);
        if (res.success && Array.isArray(res.data)) {
          setMembers(res.data);
        } else {
          setError(res.message || 'Gagal memuat daftar anggota.');
        }
      } catch {
        setError('Tidak dapat terhubung ke server.');
      } finally {
        setLoading(false);
        setRefreshing(false);
      }
    },
    [token]
  );

  useEffect(() => {
    let active = true;

    async function fetchInitial() {
      try {
        const res = await getUsers(token);
        if (!active) return;
        if (res.success && Array.isArray(res.data)) {
          setMembers(res.data);
        } else {
          setError(res.message || 'Gagal memuat daftar anggota.');
        }
      } catch {
        if (active) {
          setError('Tidak dapat terhubung ke server.');
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }

    void fetchInitial();

    return () => {
      active = false;
    };
  }, [token]);

  const stats = useMemo(() => {
    const adminCount = members.filter((m) => m.role === 'admin').length;
    const memberCount = members.filter((m) => m.role === 'member').length;
    return {
      total: members.length,
      adminCount,
      memberCount,
    };
  }, [members]);

  const filteredMembers = useMemo(() => {
    const query = search.trim().toLowerCase();
    return members.filter((m) => {
      if (roleFilter !== 'all' && m.role !== roleFilter) return false;
      if (!query) return true;
      return (
        m.name.toLowerCase().includes(query) ||
        m.username.toLowerCase().includes(query) ||
        m.email.toLowerCase().includes(query)
      );
    });
  }, [members, search, roleFilter]);

  return (
    <View style={styles.container}>
      <View style={styles.statsRow}>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Total Akun
          </ThemedText>
          <ThemedText type="smallBold" style={styles.statValue}>
            {stats.total}
          </ThemedText>
        </View>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Anggota
          </ThemedText>
          <Text style={[styles.statValue, styles.emeraldText]}>{stats.memberCount}</Text>
        </View>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Admin
          </ThemedText>
          <Text style={[styles.statValue, styles.amberText]}>{stats.adminCount}</Text>
        </View>
      </View>

      <View style={styles.toolbar}>
        <View
          style={[
            styles.searchBox,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <SymbolView
            name={{ ios: 'magnifyingglass', android: 'search', web: 'search' }}
            tintColor={theme.textSecondary}
            size={18}
          />
          <TextInput
            value={search}
            onChangeText={setSearch}
            placeholder="Cari nama, username, email..."
            placeholderTextColor={theme.textSecondary}
            style={[styles.searchInput, { color: theme.text }]}
          />
          {search.length > 0 ? (
            <Pressable onPress={() => setSearch('')} hitSlop={8}>
              <SymbolView
                name={{ ios: 'xmark', android: 'close', web: 'close' }}
                tintColor={theme.textSecondary}
                size={16}
              />
            </Pressable>
          ) : null}
        </View>

        <View style={styles.actionRow}>
          <View style={styles.filterRow}>
            {ROLE_FILTERS.map((item) => {
              const isActive = roleFilter === item.key;
              return (
                <Pressable
                  key={item.key}
                  onPress={() => setRoleFilter(item.key)}
                  style={[
                    styles.filterChip,
                    {
                      backgroundColor: isActive ? '#10B981' : theme.backgroundElement,
                      borderColor: isActive ? '#10B981' : theme.backgroundSelected,
                    },
                  ]}>
                  <Text
                    style={[
                      styles.filterChipText,
                      { color: isActive ? '#052E16' : theme.textSecondary },
                    ]}>
                    {item.label}
                  </Text>
                </Pressable>
              );
            })}
          </View>

          <Pressable
            onPress={() => loadMembers(true)}
            disabled={refreshing}
            style={({ pressed }) => [
              styles.iconButton,
              {
                backgroundColor: theme.backgroundElement,
                borderColor: theme.backgroundSelected,
              },
              pressed && styles.pressed,
            ]}>
            {refreshing ? (
              <ActivityIndicator size="small" color="#10B981" />
            ) : (
              <SymbolView
                name={{ ios: 'arrow.clockwise', android: 'refresh', web: 'refresh' }}
                tintColor={theme.text}
                size={18}
              />
            )}
          </Pressable>
        </View>
      </View>

      {error ? (
        <View style={[styles.alertBox, styles.alertError]}>
          <SymbolView
            name={{ ios: 'exclamationmark.circle', android: 'error', web: 'error' }}
            tintColor="#F43F5E"
            size={18}
          />
          <Text style={styles.alertErrorText}>{error}</Text>
          <Pressable onPress={() => setError('')} hitSlop={8}>
            <SymbolView
              name={{ ios: 'xmark', android: 'close', web: 'close' }}
              tintColor={theme.textSecondary}
              size={16}
            />
          </Pressable>
        </View>
      ) : null}

      {loading ? (
        <View style={styles.centerState}>
          <ActivityIndicator size="large" color="#10B981" />
          <ThemedText type="small" themeColor="textSecondary">
            Memuat daftar anggota...
          </ThemedText>
        </View>
      ) : filteredMembers.length === 0 ? (
        <View
          style={[
            styles.emptyBox,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <SymbolView
            name={{ ios: 'person.2', android: 'group', web: 'group' }}
            tintColor={theme.textSecondary}
            size={32}
          />
          <ThemedText type="smallBold">Tidak ada pengguna ditemukan</ThemedText>
          <ThemedText type="small" themeColor="textSecondary" style={styles.emptySubtitle}>
            Coba ubah filter peran atau kata kunci pencarian.
          </ThemedText>
        </View>
      ) : (
        <View style={styles.list}>
          {filteredMembers.map((member) => {
            const isAdmin = member.role === 'admin';
            const joinDate = member.created_at ? member.created_at.slice(0, 10) : '-';

            return (
              <View
                key={member.id}
                style={[
                  styles.card,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <View
                  style={[
                    styles.avatar,
                    isAdmin ? styles.avatarAdmin : styles.avatarMember,
                  ]}>
                  <Text
                    style={[
                      styles.avatarText,
                      { color: isAdmin ? '#D97706' : '#10B981' },
                    ]}>
                    {getInitials(member.name)}
                  </Text>
                </View>

                <View style={styles.cardInfo}>
                  <View style={styles.topRow}>
                    <ThemedText type="smallBold" numberOfLines={1} style={styles.memberName}>
                      {member.name}
                    </ThemedText>
                    <View
                      style={[
                        styles.rolePill,
                        isAdmin ? styles.roleAdmin : styles.roleMember,
                      ]}>
                      <Text
                        style={[
                          styles.rolePillText,
                          { color: isAdmin ? '#D97706' : '#10B981' },
                        ]}>
                        {isAdmin ? 'Admin' : 'Anggota'}
                      </Text>
                    </View>
                  </View>

                  <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
                    @{member.username} • #{member.id}
                  </ThemedText>
                  <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
                    {member.email}
                  </ThemedText>
                  <Text style={[styles.joinDate, { color: theme.textSecondary }]}>
                    Bergabung: {joinDate}
                  </Text>
                </View>
              </View>
            );
          })}
        </View>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    gap: Spacing.three,
  },
  statsRow: {
    flexDirection: 'row',
    gap: 8,
  },
  statCard: {
    flex: 1,
    borderRadius: 12,
    borderWidth: 1,
    padding: 12,
    gap: 4,
  },
  statValue: {
    fontSize: 18,
    lineHeight: 22,
    fontWeight: '700',
  },
  emeraldText: {
    color: '#10B981',
  },
  amberText: {
    color: '#D97706',
  },
  toolbar: {
    gap: 10,
  },
  searchBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    borderRadius: 12,
    borderWidth: 1,
    paddingHorizontal: 12,
    height: 44,
  },
  searchInput: {
    flex: 1,
    fontSize: 14,
  },
  actionRow: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },
  filterRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  filterChip: {
    borderRadius: 999,
    borderWidth: 1,
    paddingHorizontal: 12,
    paddingVertical: 6,
  },
  filterChipText: {
    fontSize: 12,
    fontWeight: '700',
  },
  iconButton: {
    width: 38,
    height: 38,
    borderRadius: 10,
    borderWidth: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  alertBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    paddingHorizontal: 12,
    paddingVertical: 10,
    borderRadius: 12,
    borderWidth: 1,
  },
  alertError: {
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  alertErrorText: {
    flex: 1,
    color: '#BE123C',
    fontSize: 13,
    fontWeight: '600',
  },
  centerState: {
    alignItems: 'center',
    justifyContent: 'center',
    paddingVertical: Spacing.five,
    gap: 10,
  },
  emptyBox: {
    borderRadius: 16,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 8,
  },
  emptySubtitle: {
    textAlign: 'center',
  },
  list: {
    gap: 10,
  },
  card: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 12,
    borderRadius: 16,
    borderWidth: 1,
    padding: 12,
  },
  avatar: {
    width: 46,
    height: 46,
    borderRadius: 14,
    alignItems: 'center',
    justifyContent: 'center',
  },
  avatarAdmin: {
    backgroundColor: 'rgba(245, 158, 11, 0.16)',
  },
  avatarMember: {
    backgroundColor: 'rgba(16, 185, 129, 0.16)',
  },
  avatarText: {
    fontSize: 15,
    fontWeight: '800',
  },
  cardInfo: {
    flex: 1,
    gap: 2,
  },
  topRow: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },
  memberName: {
    flex: 1,
    fontSize: 15,
  },
  rolePill: {
    borderRadius: 999,
    paddingHorizontal: 8,
    paddingVertical: 3,
  },
  roleAdmin: {
    backgroundColor: 'rgba(245, 158, 11, 0.16)',
  },
  roleMember: {
    backgroundColor: 'rgba(16, 185, 129, 0.16)',
  },
  rolePillText: {
    fontSize: 11,
    fontWeight: '700',
  },
  joinDate: {
    fontSize: 11,
    marginTop: 2,
  },
  pressed: {
    opacity: 0.75,
  },
});
