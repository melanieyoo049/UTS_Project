import { Image } from 'expo-image';
import { SymbolView } from 'expo-symbols';
import { useEffect, useState } from 'react';
import { StyleProp, StyleSheet, View, ViewStyle } from 'react-native';

import { ThemedText } from '@/components/themed-text';
import { useTheme } from '@/hooks/use-theme';

interface BookCoverProps {
  url?: string | null;
  title: string;
  style?: StyleProp<ViewStyle>;
  compact?: boolean;
}

/**
 * Renders a book cover image with a clean fallback placeholder when missing or failed to load.
 */
export function BookCover({ url, title, style, compact = false }: BookCoverProps) {
  const [hasError, setHasError] = useState(false);
  const theme = useTheme();

  useEffect(() => {
    setHasError(false);
  }, [url]);

  if (!url || hasError) {
    return (
      <View
        style={[
          styles.placeholder,
          { backgroundColor: theme.backgroundSelected },
          style,
        ]}>
        <SymbolView
          name={{ ios: 'book.closed', android: 'menu_book', web: 'menu_book' }}
          tintColor={theme.textSecondary}
          size={compact ? 22 : 34}
        />
        <ThemedText
          numberOfLines={2}
          style={[
            styles.placeholderTitle,
            { color: theme.textSecondary, fontSize: compact ? 10 : 11 },
          ]}>
          {title}
        </ThemedText>
      </View>
    );
  }

  return (
    <View style={[styles.imageWrapper, { backgroundColor: theme.backgroundSelected }, style]}>
      <Image
        source={{ uri: url }}
        contentFit="cover"
        style={styles.image}
        onError={() => setHasError(true)}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  imageWrapper: {
    overflow: 'hidden',
  },
  image: {
    width: '100%',
    height: '100%',
  },
  placeholder: {
    alignItems: 'center',
    justifyContent: 'center',
    padding: 8,
    gap: 6,
    overflow: 'hidden',
  },
  placeholderTitle: {
    textAlign: 'center',
    fontWeight: '500',
  },
});
